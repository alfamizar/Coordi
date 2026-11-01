using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Services;
using Compute.Core.Repository;
using Coordi.Features.InputLocation;
using Coordi.Shared.Helpers;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.Locations;

public partial class LocationsViewModel : BaseViewModel
{
    private readonly ISavedLocationsRepository _locationsRepository;

    [ObservableProperty]
    private ObservableCollection<Location> _locations = [];

    [ObservableProperty]
    private string _searchFilter = string.Empty;

    public LocationsViewModel(
        ViewModelServices services,
        ISavedLocationsRepository locationsRepository)
        : base(services)
    {
        _locationsRepository = locationsRepository;
    }

    public override async Task OnNavigatedToAsync()
    {
        await base.OnNavigatedToAsync();
        await LoadLocations();
    }

    public async Task LoadLocations()
    {
        IsBusy = true;
        try
        {
            var list = await _locationsRepository.GetAllAsync();
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                Locations.Clear();
                foreach (var loc in list)
                {
                    Locations.Add(loc);
                }
            });
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddLocation()
    {
        await _navigationService.NavigateToAsync<InputLocationViewModel>();
    }

    [RelayCommand]
    private async Task SelectLocation(Location location)
    {
        if (location == null) return;
        _selection.Select(location);
        await _navigationService.NavigateToShellRouteAsync("today");
    }

    [RelayCommand]
    private async Task DeleteLocation(Location location)
    {
        if (location == null) return;
        await _locationsRepository.DeleteAsync(location);
        await LoadLocations();
    }
}
