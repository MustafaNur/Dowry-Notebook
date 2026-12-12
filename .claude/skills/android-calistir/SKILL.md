---
name: android-calistir
description: >-
  Çeyiz Takip uygulamasını Android emülatöründe (Ceyiz_Defteri) derleyip kurma,
  açma, log okuma ve ekran görüntüsü alma; iki cihazlı (iki eş) test için ikinci
  emülatörü başlatma. Use when: "emülatörde çalıştır", "telefonda dene", "uygulamayı aç",
  "kur", "install", "run", "logcat", "çöküyor", "crash", "ekran görüntüsü",
  "iki cihazla test", "canlı eşitlemeyi dene". Do not use for: derleme ortamı / SDK /
  workload hataları (dotnet-maui-doctor kullan), yalnızca birim testi çalıştırmak
  (dotnet test yeter).
---

# Android'de çalıştır (Çeyiz Takip)

Ortamla ilgili bir hata çıkarsa (SDK, JDK, workload bulunamadı) dur ve `dotnet-maui-doctor`
skill'ine geç.

## Sabitler

| Ne | Değer |
|---|---|
| Proje | `CeyizTakip/src/CeyizTakip.App/CeyizTakip.App.csproj` (depo kökünden) |
| Hedef | `net10.0-android` |
| Paket adı | `com.mustafanur.ceyiztakip` |
| Ana emülatör | AVD `Ceyiz_Defteri` (Pixel 7, API 36), port 5554 → `emulator-5554` |
| İkinci emülatör | AVD `Kovan_Pixel`, port 5556 → `emulator-5556`. Başka bir projeye ait: yalnızca iki cihazlı test için ve kullanıcıya sorarak başlat, ayarlarını değiştirme. |
| Android SDK | `$ANDROID_HOME` (şu an `C:\dev\android-sdk`). Yoksa `C:\Program Files (x86)\Android\android-sdk` (oraya yazmak yönetici ister). |

Aşağıdaki komutlar Bash aracı içindir; `SDK` değişkenini her komutta yeniden tanımla
(kabuk durumu komutlar arasında korunmaz):

```bash
SDK="${ANDROID_HOME:-/c/Program Files (x86)/Android/android-sdk}"
ADB="$SDK/platform-tools/adb"
```

## 1. Emülatör açık mı?

```bash
"$ADB" devices
```

`emulator-5554  device` görünüyorsa 3. adıma geç.

## 2. Emülatörü başlat

Emülatör kapanmayan bir süreçtir: Bash aracında **`run_in_background: true`** ile başlat.

```bash
"$SDK/emulator/emulator.exe" -avd Ceyiz_Defteri -port 5554
```

Açılmasını bekle (ön planda, en fazla ~3 dk):

```bash
"$ADB" -s emulator-5554 wait-for-device
until [ "$("$ADB" -s emulator-5554 shell getprop sys.boot_completed | tr -d '\r')" = "1" ]; do sleep 3; done
```

## 3. Derle ve kur

Depo kökünden. İlk derleme birkaç dakika sürebilir (zaman aşımını 600000 ms yap):

```bash
dotnet build CeyizTakip/src/CeyizTakip.App/CeyizTakip.App.csproj -t:Install -f net10.0-android "-p:AdbTarget=-s emulator-5554"
```

- Derleme hatası varsa önce onu düzelt; uyarıları kullanıcıya yalnızca yeni çıktıysa söyle.
- `appsettings.json` yoksa uygulama açılır ama "ayar eksik" uyarısı gösterir; dosyayı
  sen oluşturma, CLAUDE.md §11'deki adımı kullanıcıya hatırlat.

## 4. Uygulamayı aç

```bash
"$ADB" -s emulator-5554 shell monkey -p com.mustafanur.ceyiztakip -c android.intent.category.LAUNCHER 1
```

## 5. Log oku

Yalnızca uygulamanın süreci (`Debug.WriteLine` ve .NET hataları dahil):

```bash
PID=$("$ADB" -s emulator-5554 shell pidof -s com.mustafanur.ceyiztakip | tr -d '\r')
"$ADB" -s emulator-5554 logcat -d --pid="$PID" | tail -200
```

Uygulama açılışta çöküyorsa süreç kalmaz; o zaman hata satırlarını ara:

```bash
"$ADB" -s emulator-5554 logcat -d -t 2000 | grep -iE "FATAL|AndroidRuntime|Exception|DOTNET|ceyiztakip" | tail -80
```

Temiz bir deneme için önce `"$ADB" -s emulator-5554 logcat -c` ile logu temizle.

## 6. Ekran görüntüsü

Dosyayı scratchpad klasörüne kaydet, sonra Read aracıyla bak:

```bash
"$ADB" -s emulator-5554 exec-out screencap -p > "<scratchpad>/ekran.png"
```

Kullanıcı başka cihazdan izliyorsa görüntüyü `SendUserFile` ile gönderebilirsin.

## 7. İki cihazlı test (iki eş)

1. Kullanıcıya `Kovan_Pixel`'i ikinci cihaz olarak başlatmayı sor.
2. 2. adımı `-avd Kovan_Pixel -port 5556` ile, 3-4. adımları `emulator-5556` ile tekrarla.
3. Hesaplarla giriş yapmayı ve şifre yazmayı **kullanıcı** yapar; şifre isteme, yazma.
4. Kontrol edilecekler: bütçe değişikliği, "alındı" işaretleme, ürün ekleme, silme,
   uygulamayı arka plana alıp geri getirme. Her biri diğer cihazda birkaç saniye içinde görünmeli.

## Bitince

- Emülatörü kullanıcı istemedikçe kapatma (açık kalması sonraki denemeyi hızlandırır).
  Kapatmak gerekirse: `"$ADB" -s emulator-5554 emu kill`.
- Kullanıcıya kısa Türkçe özet ver: kuruldu mu, ne görüldü, varsa log'daki hata.
