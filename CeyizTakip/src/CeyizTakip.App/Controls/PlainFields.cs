namespace CeyizTakip.App.Controls;

/// <summary>
/// Çerçevesi FieldBorder'dan gelen metin alanı: Android'deki alt çizgi gösterilmez
/// (MauiProgram.ConfigurePlainFields).
/// </summary>
public sealed class PlainEntry : Entry;

/// <summary>Alt çizgisiz tarih seçici (bkz. <see cref="PlainEntry"/>).</summary>
public sealed class PlainDatePicker : DatePicker;

public static class PlainFields
{
    /// <summary>Plain* alanlarının Android alt çizgisini kaldırır. Diğer alanlara dokunmaz.</summary>
    public static void Configure()
    {
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("PlainField", (handler, view) =>
        {
#if ANDROID
            if (view is PlainEntry)
                handler.PlatformView.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });

        Microsoft.Maui.Handlers.DatePickerHandler.Mapper.AppendToMapping("PlainField", (handler, view) =>
        {
#if ANDROID
            if (view is PlainDatePicker)
                handler.PlatformView.BackgroundTintList =
                    Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });
    }
}
