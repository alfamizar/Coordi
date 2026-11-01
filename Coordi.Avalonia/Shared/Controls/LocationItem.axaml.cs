using Avalonia;
using Avalonia.Controls;

namespace Coordi.Shared.Controls;

public partial class LocationItem : UserControl
{
    public static readonly StyledProperty<string> LocationNameProperty =
        AvaloniaProperty.Register<LocationItem, string>(nameof(LocationName), string.Empty);

    public static readonly StyledProperty<string> CoordinatesProperty =
        AvaloniaProperty.Register<LocationItem, string>(nameof(Coordinates), string.Empty);

    public static readonly StyledProperty<bool> IsDefaultProperty =
        AvaloniaProperty.Register<LocationItem, bool>(nameof(IsDefault), false);

    public event Action? DeleteClicked;

    public string LocationName
    {
        get => GetValue(LocationNameProperty);
        set => SetValue(LocationNameProperty, value);
    }

    public string Coordinates
    {
        get => GetValue(CoordinatesProperty);
        set => SetValue(CoordinatesProperty, value);
    }

    public bool IsDefault
    {
        get => GetValue(IsDefaultProperty);
        set => SetValue(IsDefaultProperty, value);
    }

    public LocationItem()
    {
        InitializeComponent();
        DeleteButton.Click += (s, e) => DeleteClicked?.Invoke();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == LocationNameProperty)
        {
            NameTextBlock.Text = LocationName;
        }
        else if (change.Property == CoordinatesProperty)
        {
            CoordinatesTextBlock.Text = Coordinates;
        }
        else if (change.Property == IsDefaultProperty)
        {
            DefaultBadge.IsVisible = IsDefault;
        }
    }
}
