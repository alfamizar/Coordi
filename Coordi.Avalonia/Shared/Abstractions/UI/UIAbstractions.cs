namespace Coordi.Shared.Abstractions.UI;

public enum DialogButton
{
    None,
    Positive,
    Negative,
    Neutral
}

public interface IDialogService
{
    Task<DialogButton> DisplayAlert(string title, string message, string accept);
    Task<DialogButton> DisplayAlert(string title, string message, string accept, string? cancel);
    Task<DialogButton> DisplayAlert(string title, string message, string accept, string? cancel, string? neutral);
}

public interface IToastService
{
    Task ShowToast(string text, TimeSpan? duration = null);
}
