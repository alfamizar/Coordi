using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Repository;
using Coordi.Features.SearchByCity;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.InputLocation;

public partial class InputLocationViewModel : BaseViewModel
{
    private readonly ISavedLocationsRepository _locationsRepository;

    [ObservableProperty]
    private string _locationName = string.Empty;

    [ObservableProperty]
    private double _latitude;

    [ObservableProperty]
    private double _longitude;

    public InputLocationViewModel(
        ViewModelServices services,
        ISavedLocationsRepository locationsRepository)
        : base(services)
    {
        _locationsRepository = locationsRepository;
    }

    [RelayCommand]
    private async Task SaveLocation()
    {
        if (string.IsNullOrWhiteSpace(LocationName))
        {
            LocationName = $"Location ({Latitude:F2}, {Longitude:F2})";
        }

        var loc = new Location
        {
            Name = LocationName,
            Latitude = Latitude,
            Longitude = Longitude
        };

        await _locationsRepository.AddAsync(loc);
        await _navigationService.NavigateBackAsync(loc);
    }

    [RelayCommand]
    private async Task SearchCity()
    {
        await _navigationService.NavigateToAsync<SearchByCityViewModel>();
    }

    [RelayCommand]
    private async Task Cancel()
    {
        await _navigationService.NavigateBackAsync();
    }
}
