using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Compute.Astro;
using Compute.Core.Domain.ReadModels;

namespace Coordi.Shared.Controls;

public class SkyChartView : Control
{
    public static readonly StyledProperty<double> LatitudeProperty =
        AvaloniaProperty.Register<SkyChartView, double>(nameof(Latitude), 0.0);

    public static readonly StyledProperty<double> LongitudeProperty =
        AvaloniaProperty.Register<SkyChartView, double>(nameof(Longitude), 0.0);

    public static readonly StyledProperty<double> JdUtcProperty =
        AvaloniaProperty.Register<SkyChartView, double>(nameof(JdUtc), AstroTime.J2000);

    public static readonly StyledProperty<bool> ShowStickFiguresProperty =
        AvaloniaProperty.Register<SkyChartView, bool>(nameof(ShowStickFigures), true);

    public static readonly StyledProperty<bool> ShowBordersProperty =
        AvaloniaProperty.Register<SkyChartView, bool>(nameof(ShowBorders), false);

    public static readonly StyledProperty<string[]> CardinalsProperty =
        AvaloniaProperty.Register<SkyChartView, string[]>(nameof(Cardinals), ["N", "E", "S", "W"]);

    public static readonly StyledProperty<string[]> PlanetNamesProperty =
        AvaloniaProperty.Register<SkyChartView, string[]>(nameof(PlanetNames), []);

    static SkyChartView()
    {
        AffectsRender<SkyChartView>(
            LatitudeProperty, LongitudeProperty, JdUtcProperty,
            ShowStickFiguresProperty, ShowBordersProperty, CardinalsProperty, PlanetNamesProperty);
    }

    public double Latitude
    {
        get => GetValue(LatitudeProperty);
        set => SetValue(LatitudeProperty, value);
    }

    public double Longitude
    {
        get => GetValue(LongitudeProperty);
        set => SetValue(LongitudeProperty, value);
    }

    public double JdUtc
    {
        get => GetValue(JdUtcProperty);
        set => SetValue(JdUtcProperty, value);
    }

    public bool ShowStickFigures
    {
        get => GetValue(ShowStickFiguresProperty);
        set => SetValue(ShowStickFiguresProperty, value);
    }

    public bool ShowBorders
    {
        get => GetValue(ShowBordersProperty);
        set => SetValue(ShowBordersProperty, value);
    }

    public string[] Cardinals
    {
        get => GetValue(CardinalsProperty);
        set => SetValue(CardinalsProperty, value);
    }

    public string[] PlanetNames
    {
        get => GetValue(PlanetNamesProperty);
        set => SetValue(PlanetNamesProperty, value);
    }

    public SkyChartView()
    {
        ClipToBounds = true;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var bounds = Bounds;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        double size = Math.Min(bounds.Width, bounds.Height);
        double cx = bounds.Width / 2.0;
        double cy = bounds.Height / 2.0;
        double radius = (size / 2.0) - 18.0;
        if (radius <= 10) return;

        // Draw sky background disc
        var skyBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#03071E"), 0.0),
                new GradientStop(Color.Parse("#080D2C"), 0.5),
                new GradientStop(Color.Parse("#0E1642"), 1.0)
            }
        };
        context.DrawEllipse(skyBrush, null, new Point(cx, cy), radius, radius);

        // Rim border
        var rimPen = new Pen(new SolidColorBrush(Color.Parse("#3C4872")), 2.0);
        context.DrawEllipse(null, rimPen, new Point(cx, cy), radius, radius);

        // Center crosshair (zenith)
        var crossPen = new Pen(new SolidColorBrush(Color.FromArgb(100, 255, 255, 255)), 1.0);
        context.DrawLine(crossPen, new Point(cx - 5, cy), new Point(cx + 5, cy));
        context.DrawLine(crossPen, new Point(cx, cy - 5), new Point(cx, cy + 5));

        // Compute Dome & horizontal positions
        var dome = SkyDome.For(JdUtc, Latitude, Longitude);

        // Draw Constellation Figures
        if (ShowStickFigures)
        {
            var linePen = new Pen(new SolidColorBrush(Color.FromArgb(110, 80, 140, 220)), 1.0);
            foreach (var line in ConstellationLines.Polylines)
            {
                for (int i = 0; i + 3 < line.Length; i += 4)
                {
                    var eqA = Coordinates.PrecessEquatorial(AstroTime.J2000, JdUtc, line[i], line[i + 1]);
                    var eqB = Coordinates.PrecessEquatorial(AstroTime.J2000, JdUtc, line[i + 2], line[i + 3]);
                    var hA = dome.Horizontal(eqA.RightAscensionDeg, eqA.DeclinationDeg);
                    var hB = dome.Horizontal(eqB.RightAscensionDeg, eqB.DeclinationDeg);

                    if (SkyDome.Project(hA.AzimuthDeg, hA.AltitudeDeg) is { } from &&
                        SkyDome.Project(hB.AzimuthDeg, hB.AltitudeDeg) is { } to)
                    {
                        context.DrawLine(linePen,
                            new Point(cx + from.X * radius, cy + from.Y * radius),
                            new Point(cx + to.X * radius, cy + to.Y * radius));
                    }
                }
            }
        }

        // Draw Stars
        foreach (var star in BrightStars.All)
        {
            var eq = Coordinates.PrecessEquatorial(AstroTime.J2000, JdUtc, star.RaDeg, star.DecDeg);
            var h = dome.Horizontal(eq.RightAscensionDeg, eq.DeclinationDeg);

            if (SkyDome.Project(h.AzimuthDeg, h.AltitudeDeg) is { } pt)
            {
                double px = cx + pt.X * radius;
                double py = cy + pt.Y * radius;

                double magBrightness = Math.Clamp((5.0 - star.Magnitude) / 5.0, 0.1, 1.0);
                double starRadius = 0.8 + 2.2 * magBrightness * (radius / 160.0);

                var starBrush = new SolidColorBrush(Color.FromArgb((byte)(255 * magBrightness), 255, 255, 255));
                context.DrawEllipse(starBrush, null, new Point(px, py), starRadius, starRadius);
            }
        }

        // Draw Sun & Moon
        var sunPos = Sun.PositionAt(JdUtc);
        var sunH = dome.Horizontal(sunPos.RightAscension, sunPos.Declination);
        if (SkyDome.Project(sunH.AzimuthDeg, sunH.AltitudeDeg) is { } sunPt)
        {
            var sunCenter = new Point(cx + sunPt.X * radius, cy + sunPt.Y * radius);
            var sunBrush = new SolidColorBrush(Color.Parse("#FFE484"));
            context.DrawEllipse(sunBrush, null, sunCenter, 6, 6);
        }

        var moonPos = Moon.PositionAt(JdUtc);
        var moonH = dome.Horizontal(moonPos.RightAscensionDeg, moonPos.DeclinationDeg);
        if (SkyDome.Project(moonH.AzimuthDeg, moonH.AltitudeDeg) is { } moonPt)
        {
            var moonCenter = new Point(cx + moonPt.X * radius, cy + moonPt.Y * radius);
            var moonBrush = new SolidColorBrush(Color.Parse("#D8E0F8"));
            context.DrawEllipse(moonBrush, null, moonCenter, 5, 5);
        }

        // Draw Cardinal labels (N, E, S, W)
        var cardLetters = Cardinals != null && Cardinals.Length >= 4 ? Cardinals : ["N", "E", "S", "W"];
        var textBrush = new SolidColorBrush(Color.Parse("#9AA8C8"));
        var typeface = new Typeface(FontFamily.Default, FontStyle.Normal, FontWeight.SemiBold);

        for (int i = 0; i < 4; i++)
        {
            double azimuth = i * 90.0 * Math.PI / 180.0;
            double at = radius + 10.0;
            double x = cx - Math.Sin(azimuth) * at;
            double y = cy - Math.Cos(azimuth) * at;

            var formattedText = new FormattedText(
                cardLetters[i],
                System.Globalization.CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                typeface,
                11.0,
                textBrush);

            context.DrawText(formattedText, new Point(x - formattedText.Width / 2.0, y - formattedText.Height / 2.0));
        }
    }
}
