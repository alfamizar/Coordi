using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Entities.Models.Route;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.Distance;

public partial class DistanceViewModel : BaseViewModel
{
    [ObservableProperty]
    private ObservableCollection<Location> _points = [];

    [ObservableProperty]
    private RouteResult? _route;

    [ObservableProperty]
    private double _pointALat = 48.8566;

    [ObservableProperty]
    private double _pointALon = 2.3522;

    [ObservableProperty]
    private double _pointBLat = 51.5074;

    [ObservableProperty]
    private double _pointBLon = -0.1278;

    [ObservableProperty]
    private string _totalDistanceText = string.Empty;

    [ObservableProperty]
    private string _directDistanceText = string.Empty;

    [ObservableProperty]
    private string _initialBearingText = string.Empty;

    [ObservableProperty]
    private string _detourRatioText = string.Empty;

    public DistanceViewModel(ViewModelServices services) : base(services)
    {
        Calculate();
    }

    [RelayCommand]
    public void Calculate()
    {
        var pts = new List<Location>
        {
            new() { Name = "Point A", Latitude = PointALat, Longitude = PointALon },
            new() { Name = "Point B", Latitude = PointBLat, Longitude = PointBLon }
        };

        Route = RoutePlanner.Measure(pts);
        if (Route != null)
        {
            double km = Route.TotalMeters / 1000.0;
            double directKm = Route.DirectMeters / 1000.0;

            TotalDistanceText = $"{km:N1} km";
            DirectDistanceText = $"{directKm:N1} km";
            InitialBearingText = $"{Route.DirectBearingDeg:F1}°";
            DetourRatioText = Route.DetourRatio.HasValue ? $"{Route.DetourRatio.Value:F2}x" : "1.00x";
        }
    }
}
