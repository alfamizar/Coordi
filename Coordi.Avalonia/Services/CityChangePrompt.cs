using System.Globalization;
using Compute.Core.Domain.Services;
using Coordi.Shared.Abstractions.UI;
using Coordi.Shared.Helpers;
using JustCompute.Resources.Strings;
using Microsoft.Extensions.Localization;

namespace Coordi.Services;

public sealed class CityChangePrompt(
    ILocationSelection selection,
    IDialogService dialogs,
    IStringLocalizer<AppStringsRes> localizer)
{
    private readonly ILocationSelection _selection = selection;
    private readonly IDialogService _dialogs = dialogs;
    private readonly IStringLocalizer<AppStringsRes> _localizer = localizer;

    public void Start() => _selection.CityChangeProposed += OnCityChangeProposed;

    private void OnCityChangeProposed(object? sender, CityChangeProposedEventArgs e) =>
        MainThread.InvokeOnMainThreadAsync(() => AskAsync(e));

    private async Task AskAsync(CityChangeProposedEventArgs e)
    {
        bool switchTown = false;

        try
        {
            var answer = await _dialogs.DisplayAlert(
                _localizer["CityChangeTitle"],
                Format("CityChangeMessage", e.To.Name, e.From.Name),
                Format("CityChangeSwitch", e.To.Name),
                Format("CityChangeKeep", e.From.Name));

            switchTown = answer == DialogButton.Positive;
        }
        finally
        {
            if (switchTown)
            {
                _selection.AcceptProposedCityChange();
            }
            else
            {
                _selection.DeclineProposedCityChange();
            }
        }
    }

    private string Format(string key, params object[] args) =>
        string.Format(CultureInfo.CurrentCulture, _localizer[key], args);
}
