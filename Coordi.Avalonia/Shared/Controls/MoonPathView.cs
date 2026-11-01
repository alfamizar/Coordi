using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Compute.Core.Domain.ReadModels;

namespace Coordi.Shared.Controls;

public class MoonPathView : Control
{
    public static readonly StyledProperty<CelestialSnapshot?> SnapshotProperty =
        AvaloniaProperty.Register<MoonPathView, CelestialSnapshot?>(nameof(Snapshot));

    public static readonly StyledProperty<DateTime?> CurrentTimeProperty =
        AvaloniaProperty.Register<MoonPathView, DateTime?>(nameof(CurrentTime));

    static MoonPathView()
    {
        AffectsRender<MoonPathView>(SnapshotProperty, CurrentTimeProperty);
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

    public MoonPathView()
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

        // Background: night sky
        var skyBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#0D102A"), 0.0),
                new GradientStop(Color.Parse("#1A1D3D"), 0.65),
                new GradientStop(Color.Parse("#060712"), 1.0)
            }
        };
        context.FillRectangle(skyBrush, new Rect(0, 0, w, h));

        // Horizon line
        var horizonPen = new Pen(new SolidColorBrush(Color.Parse("#3C4060")), 1.5,
            dashStyle: new DashStyle(new double[] { 4, 4 }, 0));
        context.DrawLine(horizonPen, new Point(0, horizonY), new Point(w, horizonY));

        // Moon Arc
        var pathGeometry = new StreamGeometry();
        using (var geomContext = pathGeometry.Open())
        {
            geomContext.BeginFigure(new Point(0, horizonY + 25), false);
            geomContext.CubicBezierTo(
                new Point(w * 0.25, 25),
                new Point(w * 0.75, 25),
                new Point(w, horizonY + 25));
        }
        var arcPen = new Pen(new SolidColorBrush(Color.Parse("#C8CFE6")), 2.0);
        context.DrawGeometry(null, arcPen, pathGeometry);

        // Current moon position based on CurrentTime
        double hour = (CurrentTime?.TimeOfDay.TotalHours ?? 12.0);
        double t = Math.Clamp(hour / 24.0, 0.0, 1.0);
        double moonX = w * t;
        double normalizedPeak = Math.Sin(t * Math.PI);
        double moonY = horizonY - (horizonY - 30) * normalizedPeak;

        // Moon glow
        var glowBrush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.FromArgb(140, 200, 215, 255), 0.0),
                new GradientStop(Color.FromArgb(0, 150, 180, 240), 1.0)
            }
        };
        context.DrawEllipse(glowBrush, null, new Point(moonX, moonY), 20, 20);

        // Moon body
        var moonBrush = new SolidColorBrush(Color.Parse("#ECE7F7"));
        context.DrawEllipse(moonBrush, null, new Point(moonX, moonY), 8, 8);
    }
}
