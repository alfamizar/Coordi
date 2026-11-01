using Coordi.Shared.Abstractions.UI;

namespace Coordi.Services;

public class DialogService : IDialogService
{
    public static Func<string, string, string, string?, string?, Task<DialogButton>>? DialogHandler { get; set; }

    public Task<DialogButton> DisplayAlert(string title, string message, string accept) =>
        DisplayAlert(title, message, accept, null, null);

    public Task<DialogButton> DisplayAlert(string title, string message, string accept, string? cancel) =>
        DisplayAlert(title, message, accept, cancel, null);

    public async Task<DialogButton> DisplayAlert(string title, string message, string accept, string? cancel, string? neutral)
    {
        if (DialogHandler != null)
        {
            return await DialogHandler(title, message, accept, cancel, neutral);
        }

        // Fallback console / log
        System.Diagnostics.Debug.WriteLine($"[ALERT] {title}: {message}");
        return DialogButton.Positive;
    }
}

public class ToastService : IToastService
{
    public static Action<string>? ToastHandler { get; set; }

    public Task ShowToast(string text, TimeSpan? duration = null)
    {
        ToastHandler?.Invoke(text);
        System.Diagnostics.Debug.WriteLine($"[TOAST] {text}");
        return Task.CompletedTask;
    }
}
