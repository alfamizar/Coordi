using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Coordi.Shared.Controls;

public class KeyValueRow : Grid
{
    public static readonly StyledProperty<string> KeyTextProperty =
        AvaloniaProperty.Register<KeyValueRow, string>(nameof(KeyText), string.Empty);

    public static readonly StyledProperty<string> ValueTextProperty =
        AvaloniaProperty.Register<KeyValueRow, string>(nameof(ValueText), string.Empty);

    private readonly TextBlock _keyLabel;
    private readonly TextBlock _valueLabel;

    public string KeyText
    {
        get => GetValue(KeyTextProperty);
        set => SetValue(KeyTextProperty, value);
    }

    public string ValueText
    {
        get => GetValue(ValueTextProperty);
        set => SetValue(ValueTextProperty, value);
    }

    public KeyValueRow()
    {
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        Margin = new Thickness(0, 4);

        _keyLabel = new TextBlock
        {
            Opacity = 0.8,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 13
        };
        Grid.SetColumn(_keyLabel, 0);

        _valueLabel = new TextBlock
        {
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 13
        };
        Grid.SetColumn(_valueLabel, 1);

        Children.Add(_keyLabel);
        Children.Add(_valueLabel);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == KeyTextProperty)
        {
            _keyLabel.Text = KeyText;
        }
        else if (change.Property == ValueTextProperty)
        {
            _valueLabel.Text = ValueText;
        }
    }
}
