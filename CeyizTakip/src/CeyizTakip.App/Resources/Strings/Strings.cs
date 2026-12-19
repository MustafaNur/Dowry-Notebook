namespace CeyizTakip.App.Resources.Strings;

/// <summary>
/// Arayüzdeki tüm Türkçe metinler. XAML'de {x:Static s:Strings.Ad} ile kullanılır.
/// </summary>
public static class Strings
{
    public const string AppName = "Çeyiz Takip";
    public const string Loading = "Yükleniyor...";
    public const string Ok = "Tamam";
    public const string Error = "Hata";
    public const string Retry = "Tekrar dene";

    // Sekmeler
    public const string TabHome = "Ana Sayfa";
    public const string TabCategories = "Kategoriler";
    public const string TabLists = "Çeyiz Listem";
    public const string TabBudget = "Bütçem";
    public const string TabSettings = "Profil";
    public const string ComingSoon = "Bu ekran bir sonraki adımda hazırlanacak.";

    // Giriş / kayıt
    public const string LoginTitle = "Giriş yap";
    public const string RegisterTitle = "Hesap oluştur";
    public const string Email = "E-posta";
    public const string Password = "Şifre";
    public const string DisplayName = "Adınız";
    public const string LoginButton = "Giriş yap";
    public const string RegisterButton = "Kayıt ol";
    public const string AppTagline = "Evlilik yolculuğunda her detay\nelinin altında";
    public const string SwitchToRegisterPrefix = "Hesabın yok mu? ";
    public const string SwitchToLoginPrefix = "Zaten hesabın var mı? ";
    public const string ShowPassword = "Şifreyi göster";
    public const string HidePassword = "Şifreyi gizle";
    public const string FillAllFields = "Lütfen tüm alanları doldurun.";
    public const string PasswordTooShort = "Şifre en az 6 karakter olmalı.";
    public const string CheckEmailToConfirm = "Kayıt tamam. E-postanıza gelen bağlantıyla hesabınızı onaylayıp giriş yapın.";
    public const string InvalidCredentials = "E-posta veya şifre hatalı.";
    public const string EmailNotConfirmed = "E-posta adresiniz henüz onaylanmamış.";
    public const string EmailAddressInvalid = "Bu e-posta adresi kabul edilmedi. Gerçek, kullandığınız bir e-posta adresi yazın.";
    public const string EmailAlreadyRegistered = "Bu e-postayla zaten bir hesap var. Giriş yapmayı deneyin.";
    public const string TooManyRequests = "Çok fazla deneme yapıldı. Birkaç dakika bekleyip tekrar deneyin.";

    // Eşleşme
    public const string PairingOverline = "EŞLEŞME";
    public const string PairingGreeting = "Hoş geldin";
    public const string PairingGreetingFormat = "Hoş geldin, {0}";
    public const string PairingTitle = "Çeyizinizi birlikte hazırlayın";
    public const string PairingIntro = "Bir kişi çeyizi oluşturur, diğeri davet koduyla katılır. Listeyi ikiniz de anında görürsünüz.";
    public const string CreateCoupleHeader = "Yeni çeyiz oluştur";
    public const string CreateCoupleHint = "Davet kodu otomatik üretilir";
    public const string CoupleName = "Çeyizin adı (ör. Ayşe & Can)";
    public const string CreateCoupleButton = "Oluştur";
    public const string PairingOr = "ya da";
    public const string JoinCoupleHeader = "Davet koduyla katıl";
    public const string JoinCoupleHint = "Eşinin paylaştığı 6 haneli kod";
    public const string JoinCoupleButton = "Katıl";
    public const string InviteCodeInvalidFormat = "Davet kodu 6 harf/rakamdan oluşmalı.";

    // Kurulum
    public const string SetupOverline = "SON ADIM";
    public const string SetupTitle = "Çeyizinizi kuralım";
    public const string SetupIntro = "Tarih ve bütçe, aylık hedefinizi belirler.";
    public const string WeddingDate = "Düğün tarihi";
    public const string TotalBudget = "Toplam bütçe";
    public const string TotalBudgetPlaceholder = "ör. 250.000";
    public const string TemplateHeader = "Hazır listeden seç";
    public const string TemplateHint = "Seçtikleriniz alınacaklar listenize eklenir; hepsini sonra değiştirebilirsiniz.";
    public const string SelectAll = "Bu kategoride tümü";
    public const string SelectNone = "Hiçbiri";
    public const string SelectedCountFormat = "{0} ürün seçili";
    public const string CategoryChipFormat = "{0} {1}";
    public const string FinishSetup = "Kurulumu tamamla";
    public const string SetupInviteHint = "Eşiniz bu kodla şimdi katılabilir; kurulumu bitirmenizi bekler.";
    public const string SetupWaitingTitle = "Eşin kurulumu tamamlıyor";
    public const string SetupWaitingText = "Düğün tarihi, bütçe ve liste eşin tarafından hazırlanıyor. Bitince ortak listeniz burada kendiliğinden açılır.";
    public const string SetupWaitingCheck = "Şimdi kontrol et";
    public const string SetupWaitingDoItMyself = "Kurulumu ben yapayım";
    public const string BudgetInvalid = "Bütçeyi rakamla yazın (ör. 250.000 veya 1.250,50).";
    public const string WeddingDateRequired = "Lütfen düğün tarihini seçin.";
    public const string WeddingDateInPast = "Düğün tarihi bugünden önce olamaz.";
    public const string CoupleNotFound = "Çeyiz bulunamadı. Lütfen tekrar giriş yapın.";
    public const string PriorityHighBadge = "Öncelikli";

    // Ana sayfa
    public const string Greeting = "Merhaba,";
    public const string DaysLeftPrefix = "Düğüne ";
    public const string DaysLeftFormat = "{0} gün";
    public const string DaysLeftSuffix = " kaldı";
    public const string WeddingIsToday = "Bugün düğün günü!";
    public const string WeddingPassed = "Mutluluklar! Düğün tarihi geçti.";
    public const string WeddingDateMissing = "Düğün tarihi girilmedi";
    public const string CompletionHeader = "Çeyiz tamamlanma durumu";
    public const string CompletionPercentFormat = "%{0}";
    public const string CompletionDone = "tamamlandı";
    public const string CompletionCountFormat = "{0} / {1} ürün alındı";
    public const string BudgetLabel = "Bütçe: ";
    public const string MonthlyTargetFormat = "Ayda {0}";
    public const string OverBudgetFormat = "Alınacakların tahmini tutarı kalan bütçeyi {0} aşıyor.";
    public const string CategoriesHeader = "Kategoriler";
    public const string JourneyTitle = "Çeyiz yolculuğumuz";
    public const string JourneySubtitle = "Yeni evimize doğru…";
    public const string JourneyTotal = "Toplam ürün";
    public const string JourneyBought = "Alınan";
    public const string JourneyRemaining = "Kalan";
    public const string CategoryEmpty = "Henüz ürün eklenmedi";
    public const string BudgetSnapshotOverline = "BÜTÇE ÖZETİ";
    public const string BudgetDetail = "Detay";
    public const string GoToList = "Listeye git";
    public const string SeeAll = "Tümü";
    public const string FeaturedHeader = "Öne çıkan alınacaklar";
    public const string FeaturedEmpty = "Alınacak ürün kalmadı. Tebrikler!";
    public const string ItemDaysLeftFormat = "{0} gün kaldı";
    public const string ItemDueToday = "Bugün";
    public const string ItemOverdue = "Gecikti";
    public const string UrgentBadge = "Acil";

    // Bütçe
    public const string BudgetOverline = "TOPLAM BÜTÇE";
    public const string BudgetSpentSuffix = "harcandı";
    public const string BudgetMonthlyTargetOverline = "AYLIK HEDEF";
    public const string BudgetMonthlyTargetHint = "Kalan süre";
    public const string BudgetTotalHeader = "Toplam bütçe";
    public const string BudgetSpent = "Harcanan";
    public const string BudgetPlanned = "Planlanan";
    public const string BudgetRemaining = "Kalan";
    public const string BudgetFree = "Boş";
    public const string BudgetMonthlyTarget = "Aylık hedef";
    public const string BudgetMonthsLeftFormat = " · {0} ay";
    public const string BudgetWithinNote = "Planlanan harcama kalan bütçenin içinde.";
    public const string BudgetByCategoryHeader = "Kategori Bazlı Harcama";
    public const string BudgetNotSet = "Toplam bütçe girilmedi. Ayarlar'dan ekleyebilirsiniz.";
    public const string BudgetCategoriesEmpty = "Fiyatı girilmiş ürün yok. Ürünlere tahmini fiyat ekledikçe dağılım burada görünür.";
    public const string PercentFormat = "%{0}";

    // Kategoriler
    public const string CategoriesOverline = "ODALAR & BÖLÜMLER";
    public const string CategoriesTitle = "Yaşam Alanları";
    public const string CategoriesSummaryFormat = "{0} bölüm • {1} parça";
    public const string CategoryProgressFormat = "{0} / {1} alındı";
    public const string CategoriesEmpty = "Henüz kategori yok. Kurulumda hazır listeden seçtiğiniz kategoriler burada görünür.";

    // Listeler
    public const string ClearCategoryFilter = "Kategori süzgecini kaldır";
    public const string ListsOverline = "ÇEYİZ & EV LİSTESİ";
    public const string ListsTitle = "Çeyiz Listem";
    public const string ListsSummaryFormat = "{0} alınacak • {1} alındı";
    public const string QuantityNeededFormat = "{0} adet gerekli";
    public const string QuantityFormat = "{0} adet";
    public const string BoughtBadge = "Alındı";
    public const string PriorityHighLabel = "Yüksek öncelik";
    public const string GroupCountFormat = "{0} ürün";
    public const string ToBuyTabFormat = "Alınacak ({0})";
    public const string BoughtTabFormat = "Alındı ({0})";
    public const string AddItem = "Ekle";
    public const string Uncategorized = "Diğer";
    public const string EmptyToBuy = "Alınacak ürün kalmadı. Yeni ürün eklemek için + düğmesine dokunun.";
    public const string EmptyBought = "Henüz alınan ürün yok. Bir ürünü aldığınızda yanındaki daireye dokunun.";
    public const string NeededByFormat = "Son tarih: {0}";
    public const string SyncFailed = "Eşitlenemedi. Değişiklikleriniz telefonda saklandı, bağlantı gelince gönderilecek.";

    // Ürün detayı
    public const string ItemOverline = "ÇEYİZ LİSTESİ";
    public const string Back = "Geri";
    public const string NewItemTitle = "Yeni ürün";
    public const string EditItemTitle = "Ürünü düzenle";
    public const string ItemName = "Ürün adı";
    public const string Category = "Kategori";
    public const string Quantity = "Adet";
    public const string QuantityDecrease = "Adedi azalt";
    public const string QuantityIncrease = "Adedi artır";
    public const string EstimatedPrice = "Tahmini birim fiyat (₺)";
    public const string ActualPrice = "Ödenen birim fiyat (₺)";
    public const string PricePlaceholder = "ör. 1.250";
    public const string IsBought = "Alındı";
    public const string Priority = "Öncelik";
    public const string PriorityHigh = "Yüksek";
    public const string PriorityNormal = "Normal";
    public const string PriorityLow = "Düşük";
    public const string HasNeededBy = "Son tarih belirle";
    public const string NeededBy = "En geç ne zaman alınmalı";
    public const string Note = "Not";
    public const string Save = "Kaydet";
    public const string Delete = "Sil";
    public const string Cancel = "Vazgeç";
    public const string DeleteItemTitle = "Ürünü sil";
    public const string DeleteItemMessage = "\"{0}\" listeden silinsin mi?";
    public const string ItemNameRequired = "Ürün adını yazın.";
    public const string QuantityInvalid = "Adet en az 1 olmalı.";
    public const string PriceInvalid = "Fiyatı rakamla yazın (ör. 1.250 veya 1.250,50).";
    public const string ItemNotFound = "Ürün bulunamadı; silinmiş olabilir.";

    // Ürün fotoğrafı
    public const string PhotoAdd = "Fotoğraf ekle";
    public const string PhotoChange = "Fotoğrafı değiştir";
    public const string PhotoPickTitle = "Ürün fotoğrafı";
    public const string PhotoFromCamera = "Fotoğraf çek";
    public const string PhotoFromGallery = "Galeriden seç";
    public const string PhotoRemove = "Fotoğrafı kaldır";
    public const string PhotoCameraUnavailable = "Bu cihazda kamera kullanılamıyor. Galeriden seçmeyi deneyin.";
    public const string PhotoPermissionDenied = "Fotoğraf için izin verilmedi. Telefon ayarlarından uygulamaya kamera izni verebilirsiniz.";
    public const string PhotoTooLarge = "Fotoğraf çok büyük. Başka bir fotoğraf seçin.";

    // Ayarlar
    public const string InviteCodeLabel = "Davet kodu";
    public const string InviteCodeHint = "Eşiniz bu kodla çeyize katılabilir.";
    public const string SignOut = "Çıkış yap";
    public const string Copy = "Kopyala";
    public const string Copied = "Kopyalandı";
    public const string SettingsOverline = "HESAP & ÇEYİZ";
    public const string SettingsTitle = "Profil";
    public const string SettingsCoupleSection = "Çeyiz";
    public const string SettingsName = "Çeyiz adı";
    public const string SettingsNamePlaceholder = "ör. Ayşe & Can";
    public const string SettingsSaved = "Kaydedildi. Eşinizin telefonunda da birkaç saniye içinde görünür.";
    public const string SettingsOffline = "İnternet bağlantısı yok. Düğün tarihi ve bütçe yalnızca çevrimiçiyken kaydedilebilir.";
    public const string CoupleNameRequired = "Çeyiz adını yazın.";
    public const string CoupleNameTooLong = "Çeyiz adı en fazla 60 karakter olabilir.";
    public const string BudgetTooLarge = "Bütçe çok büyük; en fazla ₺9.999.999.999,99 olabilir.";

    // Hatalar
    public const string NetworkError = "Sunucuya ulaşılamadı. İnternet bağlantınızı kontrol edin.";
    public const string UnknownError = "Beklenmeyen bir hata oluştu.";
    public const string MissingSettings = "Supabase ayarları bulunamadı. appsettings.json dosyasını ekleyin (bkz. appsettings.example.json).";
    // Yeni tasarım (Contemporary Heirloom): ortak başlık
    public const string Status = "Durum";
    public const string StatusToBuy = "Alınacak";
    public const string StatusOrdered = "Siparişte";
    public const string StatusBought = "Alındı";
    public const string BoughtOnFormat = "Alındı • {0}";
    public const string ItemMetaFormat = "{0} • {1} adet";

    // Ana sayfa
    public const string HomeHeadlineFormat = "{0}, hazırlığın sakin bir ritimde ilerliyor.";
    public const string GreetingMorning = "Günaydın";
    public const string GreetingDay = "İyi günler";
    public const string GreetingEvening = "İyi akşamlar";
    public const string JourneyCardOverline = "BENİM ÇEYİZ YOLCULUĞUM";
    public const string JourneyCompleteFormat = "%{0} Tamamlandı";
    public const string OpenJourney = "Yolculuğu Aç";
    public const string BoughtItemsLabel = "Alınan Ürün";
    public const string BoughtItemsTotalFormat = " / {0} ürün";
    public const string RemainingBudgetLabel = "Kalan Bütçe";
    public const string PriorityMissingHeader = "Öncelikli Eksikler";
    public const string AllList = "Tüm liste";
    public const string RecentlyAddedHeader = "Son Eklenenler";
    public const string CategoriesLink = "Kategoriler";
    public const string EmptyOverline = "YENİ BAŞLANGIÇ";
    public const string EmptyHeadline = "Hoş geldin, yeni evin için ilk adımı at.";
    public const string EmptyIntro = "Beğendiğin parçaları ekledikçe çeyiz yolculuğun burada ilmek ilmek örülecek.";
    public const string EmptyGuidance = "Henüz hiçbir kategoriye ürün eklenmedi. İlk parçanı seçerek yolculuğunu başlatabilirsin.";
    public const string AddFirstItem = "İlk ürününü ekle";
    public const string CategoryJourneyHeader = "Kategori Yolculuğu";
    public const string CategoryCountFormat = "{0} kategori";

    // Yolculuk sayfası
    public const string JourneyOverline = "HAZIRLIK YOLCULUĞU";
    public const string JourneyPageTitle = "Benim Çeyiz Yolculuğum";
    public const string JourneyPageSubtitle = "Yeni evime doğru...";
    public const string CompletedCategoriesHeader = "Tamamlanan Kategoriler";
    public const string OngoingCategoriesHeader = "Devam Eden Kategoriler";
    public const string CategoryCompleteFormat = "Tamamlandı • %{0}";
    public const string CategoryBoughtFormat = "{0} alındı";
    public const string CategoryLeftFormat = "{0} kalan";
    public const string AddProduct = "Ürün ekle";
    public const string MilestoneFirstPiece = "İlk Parça";
    public const string MilestoneFirstCategory = "İlk Kategori";
    public const string MilestoneFirstPieceTitle = "İlk parçan alındı!";
    public const string MilestoneFirstPieceText = "Yolculuğun başladı. Her parça yeni evine bir adım.";
    public const string MilestoneFirstCategoryTitle = "Bir kategoriyi tamamladın!";
    public const string MilestoneFirstCategoryTextFormat = "{0} kategorisi hazır. Bir adım daha yaklaştın.";
    public const string Milestone25Title = "Çeyizinin dörtte birini tamamladın!";
    public const string Milestone50Title = "Çeyizinin yarısını tamamladın!";
    public const string Milestone75Title = "Çeyizinin dörtte üçü hazır!";
    public const string Milestone100Title = "Çeyizin tamamlandı!";
    public const string MilestoneProgressText = "Güzel gidiyorsun. Bir adım daha yaklaştın.";
    public const string Milestone100Text = "Bütün parçalar alındı. Yeni evinizde mutluluklar!";

    // Kategoriler sayfası
    public const string CategoriesIntro = "Her oda için seçtiğiniz parçaları ve kalan ihtiyaçları keşfedin.";
    public const string CategoryAmountFormat = "Toplam {0}";

    // Bütçe
    public const string BudgetTotalSpent = "Toplam Harcama";
    public const string BudgetRemainingLabel = "Kalan Bütçe";
    public const string BudgetOrderedFormat = "{0} siparişte";
    public const string BudgetPlannedLabel = "Planlanan alınacaklar";
    public const string BudgetSpentOfFormat = "{0} / {1}";
    public const string BudgetCategoryHint = "Bir kategoriye dokunup ona bütçe ayırabilirsiniz.";
    public const string CategoryBudgetTitle = "Kategori bütçesi";
    public const string CategoryBudgetMessageFormat = "{0} için ne kadar ayırıyorsunuz? Boş bırakırsanız bütçe kaldırılır.";
    public const string RecentPurchasesHeader = "Son Harcamalar";
    public const string RecentPurchasesEmpty = "Henüz alınan ürün yok.";

    // Ürün detayı
    public const string StatusHeader = "Durum";

}
