using CeyizTakip.App.Resources.Strings;
using CeyizTakip.App.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CeyizTakip.App.ViewModels;

/// <summary>Giriş / kayıt: üstteki sekmeyle iki mod arasında geçilir.</summary>
public sealed partial class LoginViewModel(IAuthService auth, INavigationService navigation) : BaseViewModel
{
    public const int MinPasswordLength = 6;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLoginMode), nameof(SubmitText), nameof(SwitchPrefix), nameof(SwitchLink))]
    public partial bool IsRegisterMode { get; set; }

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string DisplayName { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPasswordHidden), nameof(PasswordToggleText))]
    public partial bool IsPasswordVisible { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasInfo))]
    public partial string? InfoMessage { get; set; }

    public bool HasInfo => !string.IsNullOrEmpty(InfoMessage);
    public bool IsLoginMode => !IsRegisterMode;
    public bool IsPasswordHidden => !IsPasswordVisible;
    public string PasswordToggleText => IsPasswordVisible ? Strings.HidePassword : Strings.ShowPassword;

    public string SubmitText => IsRegisterMode ? Strings.RegisterButton : Strings.LoginButton;
    public string SwitchPrefix => IsRegisterMode ? Strings.SwitchToLoginPrefix : Strings.SwitchToRegisterPrefix;
    public string SwitchLink => IsRegisterMode ? Strings.LoginButton : Strings.RegisterButton;

    [RelayCommand]
    private void ShowLogin() => SetMode(register: false);

    [RelayCommand]
    private void ShowRegister() => SetMode(register: true);

    [RelayCommand]
    private void ToggleMode() => SetMode(!IsRegisterMode);

    [RelayCommand]
    private void TogglePasswordVisibility() => IsPasswordVisible = !IsPasswordVisible;

    [RelayCommand]
    private Task SubmitAsync() => RunAsync(async () =>
    {
        InfoMessage = null;

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrEmpty(Password)
            || (IsRegisterMode && string.IsNullOrWhiteSpace(DisplayName)))
            throw new AppException(Strings.FillAllFields);

        if (IsRegisterMode && Password.Length < MinPasswordLength)
            throw new AppException(Strings.PasswordTooShort);

        if (IsRegisterMode)
        {
            var signedIn = await auth.SignUpAsync(Email, Password, DisplayName);
            if (!signedIn)
            {
                // Supabase'de e-posta onayı açıksa oturum hemen açılmaz.
                IsRegisterMode = false;
                InfoMessage = Strings.CheckEmailToConfirm;
                return;
            }
        }
        else
        {
            await auth.SignInAsync(Email, Password);
        }

        Password = string.Empty;
        await navigation.GoToStartAsync();
    });

    private void SetMode(bool register)
    {
        if (IsBusy || IsRegisterMode == register)
            return;

        IsRegisterMode = register;
        ErrorMessage = null;
        InfoMessage = null;
    }
}
