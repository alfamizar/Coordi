using Avalonia.Markup.Xaml;

namespace Coordi.Shared.Helpers;

public class LocalizeExtension : MarkupExtension
{
    public LocalizeExtension() { }

    public LocalizeExtension(string key)
    {
        Key = key;
    }

    public string Key { get; set; } = string.Empty;
    public string? FallbackValue { get; set; }

    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var val = Strings.Get(Key);
        return string.IsNullOrEmpty(val) && FallbackValue is not null ? FallbackValue : val;
    }
}
