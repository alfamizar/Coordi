using CommunityToolkit.Mvvm.ComponentModel;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Services;
using Coordi.Shared.Abstractions.Navigation;
using Coordi.Shared.Helpers;

namespace Coordi.Shared.ViewModels;

public interface ICompute
{
}

public abstract partial class BaseViewModel : ObservableObject
{
    protected readonly INavigationService _navigationService;
    protected readonly ILocationSelection _selection;
    protected readonly IDeviceLocationProvider _device;

    public static readonly int TotalNumberOfDaysInTheCurrentYear = DateTime.IsLeapYear(DateTime.UtcNow.Year) ? 366 : 365;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string title = string.Empty;

    private Location? _loadedFor;
    private int _loadsInFlight;
    private bool _hasLoadedOnce;

    protected BaseViewModel(ViewModelServices services)
    {
        _navigationService = services.Navigation;
        _selection = services.Selection;
        _device = services.Device;

        if (this is ICompute)
        {
            _selection.DeviceFixAdopted += OnDeviceFixAdopted;
        }
    }

    private void OnDeviceFixAdopted(object? sender, EventArgs e)
    {
        if (!_hasLoadedOnce) return;
        if (ReferenceEquals(_loadedFor, _selection.SelectedLocation)) return;

        _ = LoadItems();
    }

    protected virtual async Task LoadItems()
    {
        _hasLoadedOnce = true;
        Interlocked.Increment(ref _loadsInFlight);
        await MainThread.InvokeOnMainThreadAsync(() => IsBusy = true);

        try
        {
            await _selection.RestorePersistedSelectionAsync();

            _ = _selection.RefreshFromDeviceAsync();

            if (LocationIdentity.IsPlaceholder(_selection.SelectedLocation))
            {
                await _device.WaitForPendingFixAsync();
            }

            var location = _selection.SelectedLocation;
            _loadedFor = location;

            await MainThread.InvokeOnMainThreadAsync(() => GetData(location));
        }
        finally
        {
            if (Interlocked.Decrement(ref _loadsInFlight) == 0)
            {
                await MainThread.InvokeOnMainThreadAsync(() => IsBusy = false);
            }
        }
    }

    protected virtual Task GetData(Location location) => Task.CompletedTask;

    public virtual Task OnPageAppearingAsync()
    {
        if (this is not ICompute || _hasLoadedOnce)
        {
            return Task.CompletedTask;
        }

        return LoadItems();
    }

    public virtual Task OnPageDisappearingAsync() => Task.CompletedTask;

    public virtual bool OnBackButtonPressed() => _navigationService.NavigateToDefaultShellItem();

    public virtual void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (this is IQueryParameter receiver && query.TryGetValue(IQueryParameter.Key, out var parameter))
        {
            receiver.ApplyQueryParameter(parameter);
        }
    }

    public virtual Task OnNavigatedToAsync() => this is ICompute ? LoadItems() : Task.CompletedTask;
    public virtual void OnNavigatedFrom() { }
}
