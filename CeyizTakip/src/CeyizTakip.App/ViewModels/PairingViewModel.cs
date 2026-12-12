using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InviteCodeRules = CeyizTakip.Core.Models.InviteCode;

namespace CeyizTakip.App.ViewModels;

/// <summary>Eşleşme: yeni çeyiz oluştur ya da eşin davet koduyla katıl.</summary>
public sealed partial class PairingViewModel(
    ICoupleService couples,
    IAuthService auth,
    INavigationService navigation) : BaseViewModel
{
    public int InviteCodeLength => InviteCodeRules.Length;

    /// <summary>"Hoş geldin, Ayşe" (ad bilinmiyorsa yalnızca "Hoş geldin").</summary>
    public string Greeting => auth.CurrentDisplayName?.Split(' ', StringSplitOptions.RemoveEmptyEntries) is [var first, ..]
        ? string.Format(Strings.PairingGreetingFormat, first)
        : Strings.PairingGreeting;

    [ObservableProperty]
    public partial string CoupleName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string InviteCode { get; set; } = string.Empty;

    /// <summary>Davet kodunun 6 kutucukta gösterilen karakterleri.</summary>
    [ObservableProperty]
    public partial IReadOnlyList<InviteCodeSlot> InviteSlots { get; set; } = ToSlots(string.Empty);

    partial void OnInviteCodeChanged(string value) => InviteSlots = ToSlots(value);

    [RelayCommand]
    private Task CreateAsync() => RunAsync(async () =>
    {
        await couples.CreateCoupleAsync(CoupleName);
        await navigation.GoToStartAsync();   // yeni çeyiz → kurulum ekranı
    });

    [RelayCommand]
    private Task JoinAsync() => RunAsync(async () =>
    {
        await couples.JoinCoupleAsync(InviteCode);
        await navigation.GoToStartAsync();   // eşi kurulumu bitirdiyse ana sayfa, yoksa kurulum
    });

    [RelayCommand]
    private Task SignOutAsync() => RunAsync(async () =>
    {
        await auth.SignOutAsync();
        await navigation.GoToLoginAsync();
    });

    private static IReadOnlyList<InviteCodeSlot> ToSlots(string code) =>
        InviteCodeRules.ToSlots(code).Select(c => new InviteCodeSlot(c)).ToList();
}

/// <summary>Davet kodu kutucuklarından biri.</summary>
public sealed record InviteCodeSlot(string Text)
{
    public bool IsFilled => Text.Length > 0;
}
