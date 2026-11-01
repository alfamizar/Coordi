using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Compute.Astro;
using Compute.Core.Domain.Entities.Models;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.Planets;

public sealed record PlanetDisplayItem(
    string Name,
    string Altitude,
    string Azimuth,
    string DistanceAu,
    string DistanceKm);

public partial class PlanetsViewModel : BaseViewModel, ICompute
{
    [ObservableProperty]
    private ObservableCollection<PlanetDisplayItem> _planets = [];

    public PlanetsViewModel(ViewModelServices services) : base(services)
    {
    }

    protected override Task GetData(Location location)
    {
        double jd = AstroTime.JulianDay(DateTime.UtcNow);
        var dome = Compute.Core.Domain.ReadModels.SkyDome.For(jd, location.Latitude, location.Longitude);

        Planet[] allPlanets =
        [
            Planet.Mercury, Planet.Venus, Planet.Mars,
            Planet.Jupiter, Planet.Saturn, Planet.Uranus, Planet.Neptune
        ];

        var list = new List<PlanetDisplayItem>();
        foreach (var p in allPlanets)
        {
            var eq = Compute.Astro.Planets.GeocentricEquatorial(p, jd);
            var h = dome.Horizontal(eq.RightAscensionDeg, eq.DeclinationDeg);
            var distAu = Compute.Astro.Planets.GeocentricDistanceAu(p, jd);

            list.Add(new PlanetDisplayItem(
                Name: p.ToString(),
                Altitude: $"{h.AltitudeDeg:F1}°",
                Azimuth: $"{h.AzimuthDeg:F1}°",
                DistanceAu: $"{distAu:F2} AU",
                DistanceKm: $"{distAu * 149597870.7:N0} km"));
        }

        Planets = new ObservableCollection<PlanetDisplayItem>(list);
        return Task.CompletedTask;
    }
}
