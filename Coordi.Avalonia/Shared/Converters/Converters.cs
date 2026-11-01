using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Entities.Models.AstroSign;
using Compute.Core.Domain.ReadModels;
using Coordi.Shared.Helpers;

namespace Coordi.Shared.Converters;

public class BoolInverterConverter : IValueConverter
{
    public static readonly BoolInverterConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : false;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : false;
}

public class IsNotNullConverter : IValueConverter
{
    public static readonly IsNotNullConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not null;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class IsNullConverter : IValueConverter
{
    public static readonly IsNullConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is null;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class DateOnlyToShortDateConverter : IValueConverter
{
    public static readonly DateOnlyToShortDateConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateOnly d) return d.ToString("d MMMM yyyy", CultureInfo.CurrentUICulture);
        if (value is DateTime dt) return dt.ToString("d MMMM yyyy", CultureInfo.CurrentUICulture);
        return value?.ToString() ?? string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class TimeFormatConverter : IValueConverter
{
    public static readonly TimeFormatConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool is24 = Settings.Is24HourTimeFormat;
        string pattern = is24 ? "HH:mm" : "hh:mm tt";

        if (value is DateTime dt) return dt.ToString(pattern, CultureInfo.CurrentUICulture);
        if (value is TimeSpan ts)
        {
            var today = DateTime.Today.Add(ts);
            return today.ToString(pattern, CultureInfo.CurrentUICulture);
        }

        return value?.ToString() ?? string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class SkyVerdictToBrushConverter : IValueConverter
{
    public static readonly SkyVerdictToBrushConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is SkyVerdict verdict)
        {
            return verdict switch
            {
                SkyVerdict.Clear => new SolidColorBrush(Color.Parse("#0071AE")),
                SkyVerdict.Partly => new SolidColorBrush(Color.Parse("#2C6094")),
                SkyVerdict.Cloudy => new SolidColorBrush(Color.Parse("#5A6B7C")),
                _ => new SolidColorBrush(Color.Parse("#4A4A4A"))
            };
        }
        return new SolidColorBrush(Color.Parse("#4A4A4A"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class SkyVerdictToTextConverter : IValueConverter
{
    public static readonly SkyVerdictToTextConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is SkyVerdict verdict)
        {
            return verdict switch
            {
                SkyVerdict.Clear => Strings.Get("SkyVerdictClear"),
                SkyVerdict.Partly => Strings.Get("SkyVerdictPartlyCloudy"),
                SkyVerdict.Cloudy => Strings.Get("SkyVerdictOvercast"),
                _ => Strings.Get("SkyVerdictUnknown")
            };
        }
        return string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

public class ZodiacSignEnumToLocalizedStringConverter : IValueConverter
{
    public static readonly ZodiacSignEnumToLocalizedStringConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is AstroZodiacSign sign)
        {
            return Strings.Get(sign.ToString() + "Label");
        }
        return value?.ToString() ?? string.Empty;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
