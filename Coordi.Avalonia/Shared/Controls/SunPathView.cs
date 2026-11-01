using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Compute.Core.Domain.ReadModels;

namespace Coordi.Shared.Controls;

public class SunPathView : Control
{
    public static readonly StyledProperty<CelestialSnapshot?> SnapshotProperty =
        AvaloniaProperty.Register<SunPathView, CelestialSnapshot?>(nameof(Snapshot));

    public static readonly StyledProperty<DateTime?> CurrentTimeProperty =
        AvaloniaProperty.Register<SunPathView, DateTime?>(nameof(CurrentTime));

    static SunPathView()
    {
        AffectsRender<SunPathView>(SnapshotProperty, CurrentTimeProperty);
    }

    public CelestialSnapshot? Snapshot
    {
        get => GetValue(SnapshotProperty);
        set => SetValue(SnapshotProperty, value);
    }

    public DateTime? CurrentTime
    {
        get => GetValue(CurrentTimeProperty);
        set => SetValue(CurrentTimeProperty, value);
    }

    public SunPathView()
    {
        Height = 160;
        ClipToBounds = true;
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var bounds = Bounds;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        double w = bounds.Width;
        double h = bounds.Height;
        double horizonY = h * 0.65;

        // Background: sky and ground
        var skyBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#1B1746"), 0.0),
                new GradientStop(Color.Parse("#2A1E4A"), 0.65),
                new GradientStop(Color.Parse("#05060F"), 1.0)
            }
        };
        context.FillRectangle(skyBrush, new Rect(0, 0, w, h));

        // Horizon line
        var horizonPen = new Pen(new SolidColorBrush(Color.Parse("#4A4A6A")), 1.5,
            dashStyle: new DashStyle(new double[] { 4, 4 }, 0));
        context.DrawLine(horizonPen, new Point(0, horizonY), new Point(w, horizonY));

        // Draw Sun Arc
        var pathGeometry = new StreamGeometry();
        using (var geomContext = pathGeometry.Open())
        {
            geomContext.BeginFigure(new Point(0, horizonY + 20), false);
            geomContext.CubicBezierTo(
                new Point(w * 0.25, 20),
                new Point(w * 0.75, 20),
                new Point(w, horizonY + 20));
        }
        var arcPen = new Pen(new SolidColorBrush(Color.Parse("#FFE7BE")), 2.5);
        context.DrawGeometry(null, arcPen, pathGeometry);

        // Current sun position based on CurrentTime (00:00 to 24:00)
        double hour = (CurrentTime?.TimeOfDay.TotalHours ?? 12.0);
        double t = Math.Clamp(hour / 24.0, 0.0, 1.0);
        double sunX = w * t;

        // Parabolic trajectory: peak at t=0.5
        double normalizedPeak = Math.Sin(t * Math.PI);
        double sunY = horizonY - (horizonY - 25) * normalizedPeak;

        // Draw Sun glow
        var glowBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb(180, 255, 230, 100), 0.0),
                new GradientStop(Color.FromArgb(0, 255, 200, 50), 1.0)
            }
        };
        context.DrawEllipse(glowBrush, null, new Point(sunX, sunY), 22, 22);

        // Draw Sun center
        var sunBrush = new SolidColorBrush(Color.Parse("#FFF3B0"));
        context.DrawEllipse(sunBrush, null, new Point(sunX, sunY), 7, 7);
    }
}
