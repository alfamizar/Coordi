using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Services;
using Coordi.Shared.Helpers;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.SearchByCity;

public partial class SearchByCityViewModel : BaseViewModel
{
    private readonly ILocationService _locationService;

    [ObservableProperty]
    private string _searchTerm = string.Empty;

    [ObservableProperty]
    private ObservableCollection<Location> _searchResults = [];

    public SearchByCityViewModel(
        ViewModelServices services,
        ILocationService locationService)
        : base(services)
    {
        _locationService = locationService;
    }

    partial void OnSearchTermChanged(string value)
    {
        _ = SearchAsync(value);
    }

    [RelayCommand]
    private async Task SearchAsync(string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
        {
            SearchResults.Clear();
            return;
        }

        IsBusy = true;
        try
        {
            var results = await _locationService.SearchLocations(term);
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                SearchResults.Clear();
                foreach (var loc in results)
                {
                    SearchResults.Add(loc);
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"City search error: {ex}");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SelectCity(Location location)
    {
        if (location == null) return;
        _selection.Select(location);
        await _navigationService.NavigateToShellRouteAsync("today");
    }

    [RelayCommand]
    private async Task Back()
    {
        await _navigationService.NavigateBackAsync();
    }
}
