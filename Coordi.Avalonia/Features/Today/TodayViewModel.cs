using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Entities.Models.Weather;
using Compute.Core.Domain.ReadModels;
using Compute.Core.Domain.Services.Weather;
using Coordi.Shared.Helpers;
using Coordi.Shared.ViewModels;
using JustCompute.Resources.Strings;
using Microsoft.Extensions.Localization;

namespace Coordi.Features.Today;

public partial class TodayViewModel : BaseViewModel, ICompute
{
    private const int ForecastDays = 7;
    private readonly IWeatherService _weatherService;
    private readonly IStringLocalizer<AppStringsRes> _localizer;

    private (double Latitude, double Longitude, DateTime LocalDate, DateTime FetchedUtc)? _forecastFor;
    private bool _hasUserChosenDate;

    [ObservableProperty]
    private DateTime selectedDate = DateTime.Today;

    [ObservableProperty]
    private Location? location;

    [ObservableProperty]
    private string locationName = string.Empty;

    [ObservableProperty]
    private bool isPlaceholderLocation;

    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private CelestialSnapshot? snapshot;

    public string UtmFormatted => Snapshot?.Utm is { } u ? $"{u.LongZone}{u.LatZone} {u.Easting:0}m E {u.Northing:0}m N" : "—";
    public string MgrsFormatted => Snapshot?.Mgrs is { } m ? $"{m.LongZone}{m.LatZone} {m.Digraph} {m.Easting:D5} {m.Northing:D5}" : "—";

    partial void OnSnapshotChanged(CelestialSnapshot? value)
    {
        OnPropertyChanged(nameof(UtmFormatted));
        OnPropertyChanged(nameof(MgrsFormatted));
        OnPropertyChanged(nameof(HasDarkWindow));
        OnPropertyChanged(nameof(DarkWindow));
    }

    [ObservableProperty]
    private WeatherForecast? weatherForecast;

    [ObservableProperty]
    private DateTime? currentTime;

    public SkyVerdict Verdict =>
        TodaysWeather is null ? SkyVerdict.Unknown : SkySummary.VerdictFor(TodaysWeather.Condition);

    public DailyForecast? TodaysWeather
    {
        get
        {
            if (WeatherForecast?.Days is not { } days) return null;
            var date = DateOnly.FromDateTime(SelectedDate.Date);
            foreach (var day in days)
            {
                if (day.Date == date) return day;
            }
            return null;
        }
    }

    public bool HasCloudSummary => TodaysWeather?.CloudCoverPercent is not null;

    public string CloudSummary =>
        TodaysWeather?.CloudCoverPercent is { } pct
            ? string.Format(_localizer.GetString("AverageCloudLabel"), pct)
            : string.Empty;

    public bool HasDarkWindow =>
        Snapshot is { } snap && SkySummary.DarkWindow(snap.TwilightStages) is not null;

    public string DarkWindow
    {
        get
        {
            if (Snapshot is not { } snap) return string.Empty;
            var window = SkySummary.DarkWindow(snap.TwilightStages);
            if (window is null) return string.Empty;
            var durationHours = (window.Value.To - window.Value.From).TotalHours;
            return $"{window.Value.From:HH:mm} – {window.Value.To:HH:mm} ({durationHours:0.0}h)";
        }
    }

    public TodayViewModel(
        ViewModelServices services,
        IWeatherService weatherService,
        IStringLocalizer<AppStringsRes> localizer)
        : base(services)
    {
        _weatherService = weatherService;
        _localizer = localizer;
    }

    [RelayCommand]
    private void PreviousDay()
    {
        _hasUserChosenDate = true;
        SelectedDate = SelectedDate.AddDays(-1);
        _ = LoadItems();
    }

    [RelayCommand]
    private void NextDay()
    {
        _hasUserChosenDate = true;
        SelectedDate = SelectedDate.AddDays(1);
        _ = LoadItems();
    }

    [RelayCommand]
    private void GoToToday()
    {
        _hasUserChosenDate = false;
        SelectedDate = DateTime.Today;
        _ = LoadItems();
    }

    [RelayCommand]
    private async Task Refresh()
    {
        IsRefreshing = true;
        try
        {
            _forecastFor = null;
            await LoadItems();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private Task SetLocation() => _navigationService.NavigateToShellRouteAsync("locations");

    protected override async Task GetData(Location loc)
    {
        Location = loc;
        LocationName = loc.Name;
        IsPlaceholderLocation = _selection.ShouldPromptForLocation;

        var date = SelectedDate.Date;
        var offsetHours = loc.GetUtcOffsetHours(DateTime.SpecifyKind(date, DateTimeKind.Utc));

        Snapshot = await Task.Run(() => CelestialSnapshot.For(loc.Latitude, loc.Longitude, date, offsetHours));
        CurrentTime = DateTime.UtcNow.AddHours(offsetHours);

        OnPropertyChanged(nameof(Verdict));
        OnPropertyChanged(nameof(HasCloudSummary));
        OnPropertyChanged(nameof(CloudSummary));
        OnPropertyChanged(nameof(HasDarkWindow));
        OnPropertyChanged(nameof(DarkWindow));

        // Fetch forecast if needed
        if (_forecastFor is null || _forecastFor.Value.Latitude != loc.Latitude || _forecastFor.Value.Longitude != loc.Longitude)
        {
            var forecast = await _weatherService.GetDailyForecastAsync(loc.Latitude, loc.Longitude, ForecastDays);
            if (forecast != null)
            {
                WeatherForecast = forecast;
                _forecastFor = (loc.Latitude, loc.Longitude, date, DateTime.UtcNow);
                OnPropertyChanged(nameof(Verdict));
                OnPropertyChanged(nameof(HasCloudSummary));
                OnPropertyChanged(nameof(CloudSummary));
            }
        }
    }
}
