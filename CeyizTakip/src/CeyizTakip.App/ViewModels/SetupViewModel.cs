using System.ComponentModel;
using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CeyizTakip.Core.Budget;
using CeyizTakip.Core.Models;
using CeyizTakip.Core.Templates;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>
/// Kurulum: düğün tarihi, toplam bütçe ve hazır listeden ürün seçimi (kategori çipleriyle).
/// Kaydedilince çeyiz "kurulmuş" sayılır (wedding_date dolu) ve ana sayfaya geçilir.
/// </summary>
public sealed partial class SetupViewModel : BaseViewModel
{
    private readonly ICoupleService _couples;
    private readonly IAuthService _auth;
    private readonly INavigationService _navigation;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan CopiedDisplayTime = TimeSpan.FromSeconds(2);

    private Guid? _coupleId;
    private bool _setupByMe;
    private CancellationTokenSource? _poll;

    public SetupViewModel(ICoupleService couples, IAuthService auth, INavigationService navigation)
    {
        _couples = couples;
        _auth = auth;
        _navigation = navigation;

        // Varsayılan seçim: düşük öncelikliler hariç hepsi işaretli.
        Categories = TemplateCatalog.Default
            .Select(category => new TemplateCategoryChoice(category, category.Items.Select(item =>
                new TemplateChoice(category, item) { IsSelected = item.Priority != ItemPriority.Low })))
            .ToList();

        foreach (var category in Categories)
            category.PropertyChanged += OnCategoryChanged;

        SelectedCount = Categories.Sum(c => c.SelectedCount);
        SelectCategory(Categories.FirstOrDefault());
    }

    public IReadOnlyList<TemplateCategoryChoice> Categories { get; }

    /// <summary>Seçili kategorinin ürünleri (listede gösterilenler).</summary>
    [ObservableProperty]
    public partial IReadOnlyList<TemplateChoice> VisibleChoices { get; set; } = [];

    public DateTime MinimumWeddingDate => DateTime.Today;

    [ObservableProperty]
    public partial DateTime? WeddingDate { get; set; } = DateTime.Today.AddMonths(6);

    [ObservableProperty]
    public partial string BudgetText { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedCountText))]
    public partial int SelectedCount { get; set; }

    public string SelectedCountText => string.Format(Strings.SelectedCountFormat, SelectedCount);

    [RelayCommand]
    private Task LoadAsync() => RunAsync(async () =>
    {
        var couple = await _couples.GetMyCoupleAsync();
        if (couple is null || couple.WeddingDate is not null)
        {
            // Çeyiz yoksa eşleşmeye, eşi kurulumu bitirdiyse ana sayfaya gider.
            await _navigation.GoToStartAsync();
            return;
        }

        // Shell sayfayı saklar; başka bir hesapla/çeyizle gelindiyse önceki seçim geçerli olmaz.
        if (_coupleId != couple.Id)
            _setupByMe = false;
        _coupleId = couple.Id;
        InviteCode = couple.InviteCode;

        // Çeyizi oluşturan eş kurulumu yapar; davetle katılan eş onu bekler.
        IsWaitingForPartner = !_setupByMe && couple.CreatedBy != _auth.CurrentUserId;
        if (IsWaitingForPartner)
            StartPolling();
    });

    /// <summary>Eşin kurulum bitmeden katılabilmesi için gösterilen davet kodu.</summary>
    [ObservableProperty]
    public partial string InviteCode { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string CopyText { get; set; } = Strings.Copy;

    [RelayCommand]
    private async Task CopyInviteCodeAsync()
    {
        if (string.IsNullOrEmpty(InviteCode))
            return;

        await Clipboard.Default.SetTextAsync(InviteCode);
        CopyText = Strings.Copied;
        await Task.Delay(CopiedDisplayTime);
        CopyText = Strings.Copy;
    }

    /// <summary>Davetle katılan eş, çeyizi oluşturan eşin kurulumu bitirmesini bekliyor.</summary>
    [ObservableProperty]
    public partial bool IsWaitingForPartner { get; set; }

    /// <summary>Bekleme ekranındaki "Şimdi kontrol et": kurulum bittiyse ana sayfaya gider.</summary>
    [RelayCommand]
    private Task CheckNowAsync() => RunAsync(async () =>
    {
        var couple = await _couples.GetMyCoupleAsync();
        if (couple is null || couple.WeddingDate is not null)
        {
            StopPolling();
            await _navigation.GoToStartAsync();
        }
    });

    /// <summary>Eş kurulumu yapmıyorsa katılan eş de yapabilir (sunucu ikinci kurulumu yok sayar).</summary>
    [RelayCommand]
    private void SetupMyself()
    {
        _setupByMe = true;
        IsWaitingForPartner = false;
        StopPolling();
    }

    /// <summary>Sayfa kapanınca bekleme kontrolünü durdurur.</summary>
    public void StopPolling()
    {
        _poll?.Cancel();
        _poll?.Dispose();
        _poll = null;
    }

    private void StartPolling()
    {
        StopPolling();
        _poll = new CancellationTokenSource();
        _ = PollAsync(_poll.Token);
    }

    // Eşin kurulumu bitirip bitirmediğine birkaç saniyede bir bakar (tek satırlık sorgu).
    private async Task PollAsync(CancellationToken token)
    {
        using var timer = new PeriodicTimer(PollInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(token))
            {
                Couple? couple;
                try
                {
                    couple = await _couples.GetMyCoupleAsync();
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    continue;   // bağlantı yoksa sonraki turda yeniden dener
                }

                if (token.IsCancellationRequested)
                    return;
                if (couple is null || couple.WeddingDate is not null)
                {
                    StopPolling();
                    await _navigation.GoToStartAsync();
                    return;
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    [RelayCommand]
    private void SelectCategory(TemplateCategoryChoice? category)
    {
        if (category is null)
            return;

        foreach (var c in Categories)
            c.IsCurrent = ReferenceEquals(c, category);
        VisibleChoices = category.Choices;
    }

    /// <summary>Gösterilen kategorideki ürünlerin hepsini seçer.</summary>
    [RelayCommand]
    private void SelectAll() => SetVisible(true);

    /// <summary>Gösterilen kategorideki ürünlerin seçimini kaldırır.</summary>
    [RelayCommand]
    private void SelectNone() => SetVisible(false);

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (WeddingDate is not { } date)
            throw new AppException(Strings.WeddingDateRequired);
        if (date.Date < DateTime.Today)
            throw new AppException(Strings.WeddingDateInPast);
        if (!MoneyParser.TryParse(BudgetText, out var budget))
            throw new AppException(Strings.BudgetInvalid);

        var coupleId = _coupleId ?? throw new AppException(Strings.CoupleNotFound);
        var userId = _auth.CurrentUserId ?? throw new AppException(Strings.CoupleNotFound);

        var selected = Categories
            .SelectMany(c => c.Choices)
            .Where(c => c.IsSelected)
            .Select(c => (c.Category, c.Item));
        var (categories, items) = TemplateCatalog.CreateForCouple(coupleId, userId, selected, DateTimeOffset.UtcNow);

        await _couples.CompleteSetupAsync(coupleId, DateOnly.FromDateTime(date), budget, categories, items);
        await _navigation.GoToMainAsync();
    });

    private void SetVisible(bool value)
    {
        foreach (var choice in VisibleChoices)
            choice.IsSelected = value;
    }

    private void OnCategoryChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TemplateCategoryChoice.SelectedCount))
            SelectedCount = Categories.Sum(c => c.SelectedCount);
    }
}
