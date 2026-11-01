using Coordi.Shared.Abstractions.Navigation;
using Coordi.Shared.ViewModels;

namespace Coordi.Services;

public class NavigationService : INavigationService
{
    public static NavigationService? Instance { get; private set; }

    private readonly Stack<BaseViewModel> _navigationStack = new();
    private readonly IServiceProvider _serviceProvider;
    private Action<BaseViewModel>? _viewChangedHandler;
    private BaseViewModel? _currentViewModel;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        Instance = this;
    }

    public void RegisterViewChangedHandler(Action<BaseViewModel> handler)
    {
        _viewChangedHandler = handler;
        if (_currentViewModel != null)
        {
            _viewChangedHandler(_currentViewModel);
        }
    }

    public Task NavigateToAsync<TViewModel>(object? parameter = null)
    {
        var vm = (BaseViewModel)_serviceProvider.GetService(typeof(TViewModel))!;
        if (vm is IQueryParameter qp && parameter != null)
        {
            qp.ApplyQueryParameter(parameter);
        }

        if (_currentViewModel != null)
        {
            _navigationStack.Push(_currentViewModel);
        }

        _currentViewModel = vm;
        _viewChangedHandler?.Invoke(vm);
        _ = vm.OnNavigatedToAsync();
        return Task.CompletedTask;
    }

    public Task NavigateToShellRouteAsync(string route)
    {
        var cleanRoute = route.TrimStart('/');
        Type? vmType = cleanRoute.ToLowerInvariant() switch
        {
            "today" => typeof(Features.Today.TodayViewModel),
            "locations" => typeof(Features.Locations.LocationsViewModel),
            "suneclipses" => typeof(Features.SunEclipses.SunEclipsesViewModel),
            "mooneclipses" => typeof(Features.MoonEclipses.MoonEclipsesViewModel),
            "ruler" or "distance" => typeof(Features.Distance.DistanceViewModel),
            "speedanddistance" => typeof(Features.SpeedAndDistance.SpeedAndDistanceViewModel),
            "optics" => typeof(Features.Optics.OpticsViewModel),
            "skychart" => typeof(Features.SkyChart.SkyChartViewModel),
            "planets" => typeof(Features.Planets.PlanetsViewModel),
            "converter" => typeof(Features.Converter.ConverterViewModel),
            "settings" => typeof(Features.Settings.SettingsViewModel),
            "inputlocation" => typeof(Features.InputLocation.InputLocationViewModel),
            "searchbycity" => typeof(Features.SearchByCity.SearchByCityViewModel),
            _ => typeof(Features.Today.TodayViewModel)
        };

        var vm = (BaseViewModel)_serviceProvider.GetService(vmType)!;
        _navigationStack.Clear();
        _currentViewModel = vm;
        _viewChangedHandler?.Invoke(vm);
        _ = vm.OnNavigatedToAsync();
        return Task.CompletedTask;
    }

    public Task NavigateBackAsync(object? result = null)
    {
        if (_navigationStack.Count > 0)
        {
            var previous = _navigationStack.Pop();
            _currentViewModel = previous;
            _viewChangedHandler?.Invoke(previous);

            if (previous is IResultHandler rh && result != null)
            {
                rh.ApplyResult(result);
            }
            _ = previous.OnNavigatedToAsync();
        }
        else
        {
            NavigateToDefaultShellItem();
        }

        return Task.CompletedTask;
    }

    public bool NavigateToDefaultShellItem()
    {
        NavigateToShellRouteAsync("today");
        return true;
    }

    public void QuitApp()
    {
        Environment.Exit(0);
    }
}
