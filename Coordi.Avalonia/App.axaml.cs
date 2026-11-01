using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Compute.Core.Domain.Services;
using Compute.Core.Domain.Services.Moon;
using Compute.Core.Domain.Services.Sun;
using Compute.Core.Domain.Services.Weather;
using Compute.Core.Repository;
using Coordi.Features.Converter;
using Coordi.Features.Distance;
using Coordi.Features.InputLocation;
using Coordi.Features.Locations;
using Coordi.Features.MoonEclipses;
using Coordi.Features.Optics;
using Coordi.Features.Planets;
using Coordi.Features.SearchByCity;
using Coordi.Features.Settings;
using Coordi.Features.SkyChart;
using Coordi.Features.SpeedAndDistance;
using Coordi.Features.SunEclipses;
using Coordi.Features.Today;
using Coordi.Services;
using Coordi.Shared.Abstractions.Navigation;
using Coordi.Shared.Abstractions.UI;
using Coordi.Shared.Theming;
using Coordi.Shared.ViewModels;
using Coordi.ViewModels;
using Coordi.Views;
using JustCompute.Persistence.Repository;
using JustCompute.Persistence.Repository.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Coordi;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        // Apply theme
        var themeManager = Services.GetRequiredService<ThemeManager>();
        themeManager.ApplyTheme();

        // Install world cities database if needed
        InstallDatabase(Services.GetRequiredService<DatabasePaths>());

        var mainVm = Services.GetRequiredService<MainViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Desktop MainWindow is configured in Coordi.Desktop or fallback window
            var windowType = Type.GetType("Coordi.Desktop.MainWindow, Coordi.Desktop");
            if (windowType != null)
            {
                var win = (Avalonia.Controls.Window)Activator.CreateInstance(windowType)!;
                win.DataContext = mainVm;
                desktop.MainWindow = win;
            }
            else
            {
                desktop.MainWindow = new Avalonia.Controls.Window
                {
                    Title = "Coordi",
                    Width = 900,
                    Height = 700,
                    Content = new MainView { DataContext = mainVm }
                };
            }
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            singleView.MainView = new MainView { DataContext = mainVm };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<ThemeManager>();

        // Persistence & database
        services.AddSingleton(DatabasePaths.Default);
        services.AddSingleton<AppDatabaseConnection>();
        services.AddSingleton<ISavedLocationsRepository, SavedLocationsRepository>();
        services.AddSingleton<IWorldCitiesRepository, WorldCitiesRepository>();

        // Domain & Services
        services.AddSingleton<ILocationService, LocationService>();
        services.AddSingleton<GPSLocationService>();
        services.AddSingleton<IDeviceLocationProvider>(sp => sp.GetRequiredService<GPSLocationService>());
        services.AddSingleton<IDeviceLocationTracker>(sp => sp.GetRequiredService<GPSLocationService>());
        services.AddSingleton<IPermissionGateService, PermissionGateService>();
        services.AddSingleton<ILocationSelectionStore, PreferencesLocationSelectionStore>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<ILocationSelection, LocationSelectionService>();
        services.AddSingleton<CityChangePrompt>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IToastService, ToastService>();
        services.AddSingleton<IMoonService, MoonService>();
        services.AddSingleton<ISunService, SunService>();
        services.AddSingleton(_ => new HttpClient { Timeout = TimeSpan.FromSeconds(10) });
        services.AddSingleton<IWeatherService, WeatherService>();
        services.AddSingleton<NavigationService>();
        services.AddSingleton<INavigationService>(sp => sp.GetRequiredService<NavigationService>());
        services.AddSingleton<ViewModelServices>();

        services.AddLogging(b => b.AddDebug());
        services.AddLocalization();

        // Features ViewModels
        services.AddTransient<TodayViewModel>();
        services.AddTransient<LocationsViewModel>();
        services.AddTransient<SunEclipsesViewModel>();
        services.AddTransient<MoonEclipsesViewModel>();
        services.AddTransient<DistanceViewModel>();
        services.AddTransient<SpeedAndDistanceViewModel>();
        services.AddTransient<OpticsViewModel>();
        services.AddTransient<SkyChartViewModel>();
        services.AddTransient<PlanetsViewModel>();
        services.AddTransient<ConverterViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<InputLocationViewModel>();
        services.AddTransient<SearchByCityViewModel>();

        // Shell
        services.AddSingleton<MainViewModel>();
    }

    private static void InstallDatabase(DatabasePaths paths)
    {
        try
        {
            CatalogueInstaller.Install(paths, OpenShippedDatabase, false);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to install database: {ex}");
        }
    }

    private static Stream? OpenShippedDatabase()
    {
        try
        {
            var uri = new Uri("avares://Coordi.Avalonia/Assets/geo_world.db");
            if (AssetLoader.Exists(uri))
            {
                return AssetLoader.Open(uri);
            }
        }
        catch
        {
            // fallback to direct file if exists
        }

        var direct = Path.Combine(AppContext.BaseDirectory, "Assets", "geo_world.db");
        if (File.Exists(direct))
        {
            return File.OpenRead(direct);
        }

        return null;
    }
}
