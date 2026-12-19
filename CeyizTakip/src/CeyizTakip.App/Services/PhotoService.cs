using CeyizTakip.App.Resources.Strings;
using CeyizTakip.Core.Models;
using Supabase.Storage.Exceptions;

namespace CeyizTakip.App.Services;

/// <summary>Fotoğraf nereden alınacak.</summary>
public enum PhotoSource { Camera, Gallery }

/// <summary>
/// Ürün fotoğrafları. Fotoğraf önce cihaza kaydedilir (çevrimdışı da görünür),
/// eşitleme sırasında Storage'a yüklenir; eşin telefonu indirip yine cihazda saklar.
/// </summary>
public interface IPhotoService
{
    /// <summary>
    /// Kamerayla çeker ya da galeriden seçer, küçültüp cihaza kaydeder ve Storage yolunu döner.
    /// Kullanıcı vazgeçerse null. Yükleme yapılmaz; o iş eşitlemenindir.
    /// </summary>
    Task<string?> TakeAsync(PhotoSource source, Guid itemId);

    /// <summary>Cihazdaki dosyayı Storage'a yükler. Daha önce yüklenmişse sorun saymaz.</summary>
    Task UploadAsync(string path);

    /// <summary>Cihazda olmayan fotoğrafları indirir (hata olursa sessizce geçer). En az biri indiyse true.</summary>
    Task<bool> DownloadMissingAsync(IEnumerable<string> paths);

    /// <summary>Storage'dan siler. Zaten yoksa sorun saymaz.</summary>
    Task DeleteRemoteAsync(IReadOnlyCollection<string> paths);
}

/// <summary>
/// Fotoğrafların cihazdaki yeri. Static: ekranlarda satır oluştururken DI'sız kullanılır.
/// Yol "couple/item/dosya.jpg" biçimindedir; cihazda AppData/photos altında aynı klasörlerle durur.
/// </summary>
public static class PhotoStore
{
    public static string Root => Path.Combine(FileSystem.AppDataDirectory, "photos");

    public static string LocalFile(string path) =>
        Path.Combine(Root, path.Replace('/', Path.DirectorySeparatorChar));

    /// <summary>Fotoğraf cihazdaysa dosya yolu, değilse null (Image.Source'a verilebilir).</summary>
    public static string? CachedFile(string? path)
    {
        if (string.IsNullOrEmpty(path))
            return null;
        var file = LocalFile(path);
        return File.Exists(file) ? file : null;
    }

    /// <summary>Çıkışta: başka bir kullanıcı giriş yaparsa eski fotoğrafları görmesin.</summary>
    public static void Clear()
    {
        if (Directory.Exists(Root))
            Directory.Delete(Root, recursive: true);
    }
}

public sealed class PhotoService(Supabase.Client client, ICoupleService couples) : IPhotoService
{
    private const string Bucket = "item-photos";

    // ~1280 px ve %80 kalite: telefonda net, dosya ~150-300 KB (kova sınırı 1 MB).
    private static MediaPickerOptions PickerOptions => new()
    {
        Title = Strings.PhotoPickTitle,
        MaximumWidth = 1280,
        MaximumHeight = 1280,
        CompressionQuality = 80,
        RotateImage = true,
        PreserveMetaData = false   // konum gibi EXIF bilgileri yüklenmesin
    };

    public async Task<string?> TakeAsync(PhotoSource source, Guid itemId)
    {
        var coupleId = (await couples.GetCachedCoupleAsync())?.Id ?? throw new AppException(Strings.CoupleNotFound);

        FileResult? result;
        try
        {
            result = source == PhotoSource.Camera
                ? await MainThread.InvokeOnMainThreadAsync(() => MediaPicker.Default.CapturePhotoAsync(PickerOptions))
                : (await MainThread.InvokeOnMainThreadAsync(() => MediaPicker.Default.PickPhotosAsync(PickerOptions)))
                    .FirstOrDefault();
        }
        catch (FeatureNotSupportedException)
        {
            throw new AppException(Strings.PhotoCameraUnavailable);
        }
        catch (PermissionException)
        {
            throw new AppException(Strings.PhotoPermissionDenied);
        }

        if (result is null)
            return null;

        var path = ItemPhotoPath.Create(coupleId, itemId, Guid.NewGuid());
        var file = PhotoStore.LocalFile(path);
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);

        await using (var source_ = await result.OpenReadAsync())
        await using (var target = File.Create(file))
            await source_.CopyToAsync(target);

        // MediaPicker'ın önbellekte bıraktığı geçici kopya (yalnızca kendi önbelleğimizdekini sil, galeri dosyasına dokunma).
        try
        {
            if (result.FullPath is { } temp && temp.StartsWith(FileSystem.CacheDirectory, StringComparison.Ordinal) && File.Exists(temp))
                File.Delete(temp);
        }
        catch (IOException)
        {
            // Silinemezse sistem önbelleği zamanla temizler.
        }

        if (new FileInfo(file).Length > 1024 * 1024)
        {
            File.Delete(file);
            throw new AppException(Strings.PhotoTooLarge);
        }
        return path;
    }

    public async Task UploadAsync(string path)
    {
        var file = PhotoStore.LocalFile(path);
        if (!File.Exists(file))
            throw new FileNotFoundException(file);

        try
        {
            await client.Storage.From(Bucket).Upload(file, path,
                new Supabase.Storage.FileOptions { ContentType = "image/jpeg", Upsert = false });
        }
        catch (SupabaseStorageException ex) when (ex.Reason == FailureHint.Reason.AlreadyExists)
        {
            // Önceki denemede yüklenmiş ama işaret silinememiş: sorun yok.
        }
    }

    public async Task<bool> DownloadMissingAsync(IEnumerable<string> paths)
    {
        var any = false;
        foreach (var path in paths.Distinct())
        {
            if (PhotoStore.CachedFile(path) is not null)
                continue;
            try
            {
                var bytes = await client.Storage.From(Bucket).DownloadAsync(path, null);
                var file = PhotoStore.LocalFile(path);
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                // Yarım dosya kalmasın: önce geçici ada yaz, sonra taşı.
                var temp = file + ".part";
                await File.WriteAllBytesAsync(temp, bytes);
                File.Move(temp, file, overwrite: true);
                any = true;
            }
            catch (Exception ex)
            {
                // Çevrimdışı ya da dosya henüz yüklenmemiş (eş yüklemeden önce satır gelmez ama yine de):
                // bir sonraki eşitlemede tekrar denenir; bu arada kategori görseli gösterilir.
                System.Diagnostics.Debug.WriteLine($"Fotoğraf indirilemedi ({path}): {ex.Message}");
            }
        }
        return any;
    }

    public async Task DeleteRemoteAsync(IReadOnlyCollection<string> paths)
    {
        if (paths.Count == 0)
            return;
        // Storage, olmayan dosyalar için hata vermez; yalnızca var olanları siler.
        await client.Storage.From(Bucket).RemoveAsync(paths.ToList());
    }
}
