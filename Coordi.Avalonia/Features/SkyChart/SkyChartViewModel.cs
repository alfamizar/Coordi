using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Astro;
using Compute.Core.Domain.Entities.Models;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.SkyChart;

public partial class SkyChartViewModel : BaseViewModel, ICompute
{
    [ObservableProperty]
    private double _latitude = 48.8566;

    [ObservableProperty]
    private double _longitude = 2.3522;

    [ObservableProperty]
    private double _jdUtc = AstroTime.JulianDay(DateTime.UtcNow);

    [ObservableProperty]
    private bool _showStickFigures = true;

    [ObservableProperty]
    private bool _showBorders = false;

    [ObservableProperty]
    private DateTime _displayTime = DateTime.UtcNow;

    public SkyChartViewModel(ViewModelServices services) : base(services)
    {
    }

    protected override Task GetData(Location location)
    {
        Latitude = location.Latitude;
        Longitude = location.Longitude;
        UpdateJulianDay();
        return Task.CompletedTask;
    }

    [RelayCommand]
    private void PreviousHour()
    {
        DisplayTime = DisplayTime.AddHours(-1);
        UpdateJulianDay();
    }

    [RelayCommand]
    private void NextHour()
    {
        DisplayTime = DisplayTime.AddHours(1);
        UpdateJulianDay();
    }

    [RelayCommand]
    private void Now()
    {
        DisplayTime = DateTime.UtcNow;
        UpdateJulianDay();
    }

    [RelayCommand]
    private void ToggleStickFigures()
    {
        ShowStickFigures = !ShowStickFigures;
    }

    private void UpdateJulianDay()
    {
        JdUtc = AstroTime.JulianDay(DisplayTime.ToUniversalTime());
    }
}
