namespace CeyizTakip.App.Services;

/// <summary>Onay kutusu gibi diyaloglar. ViewModel'ler sayfaya doğrudan bağlı kalmasın diye.</summary>
public interface IDialogService
{
    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);

    /// <summary>Tek satırlık metin ister. Vazgeçilirse null döner.</summary>
    Task<string?> PromptAsync(string title, string message, string accept, string cancel,
        string? initialValue = null, Keyboard? keyboard = null);

    /// <summary>Alttan açılan seçenek listesi. Seçilen metni, vazgeçilirse null döner.</summary>
    Task<string?> ChooseAsync(string title, string cancel, string? destruction, params string[] options);
}

public sealed class DialogService : IDialogService
{
    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel) =>
        MainThread.InvokeOnMainThreadAsync(() =>
            Shell.Current.DisplayAlertAsync(title, message, accept, cancel));

    public Task<string?> PromptAsync(string title, string message, string accept, string cancel,
        string? initialValue = null, Keyboard? keyboard = null) =>
        MainThread.InvokeOnMainThreadAsync(() =>
            Shell.Current.DisplayPromptAsync(title, message, accept, cancel,
                initialValue: initialValue ?? string.Empty, keyboard: keyboard ?? Keyboard.Default));

    public async Task<string?> ChooseAsync(string title, string cancel, string? destruction, params string[] options)
    {
        var choice = await MainThread.InvokeOnMainThreadAsync(() =>
            Shell.Current.DisplayActionSheetAsync(title, cancel, destruction, options));
        return choice is null || choice == cancel ? null : choice;
    }
}
