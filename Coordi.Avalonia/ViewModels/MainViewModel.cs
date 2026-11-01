using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Coordi.Services;
using Coordi.Shared.Helpers;
using Coordi.Shared.ViewModels;

namespace Coordi.ViewModels;

public sealed record NavigationItem(string Route, string Title, string Icon);

public partial class MainViewModel : ObservableObject
{
    private readonly NavigationService _navigationService;

    [ObservableProperty]
    private BaseViewModel? _currentView;

    [ObservableProperty]
    private NavigationItem? _selectedItem;

    [ObservableProperty]
    private bool _isPaneOpen = true;

    public string AppTitle => AppMetadata.Name;
    public string AppVersion => AppMetadata.Version;

    public ObservableCollection<NavigationItem> NavigationItems { get; } =
    [
        new("today", "Today", "🌌"),
        new("locations", "Locations", "📍"),
        new("sunEclipses", "Solar Eclipses", "☀️"),
        new("moonEclipses", "Lunar Eclipses", "🌙"),
        new("ruler", "Ruler", "📏"),
        new("speedAndDistance", "Speed & Distance", "🛰️"),
        new("optics", "Optics", "📷"),
        new("skyChart", "Sky Chart", "✨"),
        new("planets", "Planets", "🪐"),
        new("converter", "Converter", "🔁"),
        new("settings", "Settings", "⚙️")
    ];

    public MainViewModel(NavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.RegisterViewChangedHandler(vm =>
        {
            CurrentView = vm;
        });

        SelectedItem = NavigationItems[0];
        _navigationService.NavigateToShellRouteAsync("today");
    }

    partial void OnSelectedItemChanged(NavigationItem? value)
    {
        if (value != null)
        {
            _navigationService.NavigateToShellRouteAsync(value.Route);
        }
    }

    [RelayCommand]
    private void TogglePane()
    {
        IsPaneOpen = !IsPaneOpen;
    }
}
