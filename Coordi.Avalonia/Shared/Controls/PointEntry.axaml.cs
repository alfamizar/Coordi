using Avalonia;
using Avalonia.Controls;

namespace Coordi.Shared.Controls;

public partial class PointEntry : UserControl
{
    public static readonly StyledProperty<string> HeaderTextProperty =
        AvaloniaProperty.Register<PointEntry, string>(nameof(HeaderText), string.Empty);

    public static readonly StyledProperty<double> LatitudeProperty =
        AvaloniaProperty.Register<PointEntry, double>(nameof(Latitude), 0.0);

    public static readonly StyledProperty<double> LongitudeProperty =
        AvaloniaProperty.Register<PointEntry, double>(nameof(Longitude), 0.0);

    public string HeaderText
    {
        get => GetValue(HeaderTextProperty);
        set => SetValue(HeaderTextProperty, value);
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

    public PointEntry()
    {
        InitializeComponent();

        LatitudeTextBox.TextChanged += (s, e) =>
        {
            if (double.TryParse(LatitudeTextBox.Text, System.Globalization.CultureInfo.InvariantCulture, out var lat))
            {
                Latitude = lat;
            }
        };

        LongitudeTextBox.TextChanged += (s, e) =>
        {
            if (double.TryParse(LongitudeTextBox.Text, System.Globalization.CultureInfo.InvariantCulture, out var lon))
            {
                Longitude = lon;
            }
        };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == HeaderTextProperty)
        {
            HeaderTextBlock.Text = HeaderText;
        }
        else if (change.Property == LatitudeProperty)
        {
            if (LatitudeTextBox.Text != Latitude.ToString("F5", System.Globalization.CultureInfo.InvariantCulture))
            {
                LatitudeTextBox.Text = Latitude.ToString("F5", System.Globalization.CultureInfo.InvariantCulture);
            }
        }
        else if (change.Property == LongitudeProperty)
        {
            if (LongitudeTextBox.Text != Longitude.ToString("F5", System.Globalization.CultureInfo.InvariantCulture))
            {
                LongitudeTextBox.Text = Longitude.ToString("F5", System.Globalization.CultureInfo.InvariantCulture);
            }
        }
    }
}
