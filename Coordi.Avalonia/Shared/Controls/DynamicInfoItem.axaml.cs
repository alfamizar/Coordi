using Avalonia;
using Avalonia.Controls;

namespace Coordi.Shared.Controls;

public partial class DynamicInfoItem : UserControl
{
    public static readonly StyledProperty<string> TitleProperty =
        AvaloniaProperty.Register<DynamicInfoItem, string>(nameof(Title), string.Empty);

    public static readonly StyledProperty<string> ValueProperty =
        AvaloniaProperty.Register<DynamicInfoItem, string>(nameof(Value), string.Empty);

    public static readonly StyledProperty<string> IconProperty =
        AvaloniaProperty.Register<DynamicInfoItem, string>(nameof(Icon), string.Empty);

    public string Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public string Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public DynamicInfoItem()
    {
        InitializeComponent();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == TitleProperty)
        {
            TitleTextBlock.Text = Title;
        }
        else if (change.Property == ValueProperty)
        {
            ValueTextBlock.Text = Value;
        }
        else if (change.Property == IconProperty)
        {
            IconTextBlock.Text = Icon;
        }
    }
}
