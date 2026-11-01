using Compute.Core.Domain.Entities.Models.Distance;
using Compute.Core.Domain.Entities.Models.Speed;
using Coordi.Shared.Theming;

namespace Coordi.Shared.Helpers;

public static class Settings
{
    public static AppThemeId ThemeId
    {
        get
        {
            string? stored = Preferences.Get<string?>(nameof(ThemeId), null);
            if (stored is not null && Enum.TryParse<AppThemeId>(stored, true, out var themeId))
            {
                return themeId;
            }

            return AppThemeId.System;
        }
        set => Preferences.Set(nameof(ThemeId), value.ToString());
    }

    public static DistanceType DistanceType
    {
        get
        {
            var raw = Preferences.Get(nameof(DistanceType), DistanceType.Kilometers.ToString());
            if (Enum.TryParse<DistanceType>(raw, true, out var dt))
            {
                return dt;
            }
            return DistanceType.Kilometers;
        }
        set => Preferences.Set(nameof(DistanceType), value.ToString());
    }

    public static SpeedType SpeedType
    {
        get
        {
            var raw = Preferences.Get(nameof(SpeedType), SpeedType.MetersPerSecond.ToString());
            if (Enum.TryParse<SpeedType>(raw, true, out var st))
            {
                return st;
            }
            return SpeedType.MetersPerSecond;
        }
        set => Preferences.Set(nameof(SpeedType), value.ToString());
    }

    public static bool Is24HourTimeFormat
    {
        get => Preferences.Get(nameof(Is24HourTimeFormat), true);
        set => Preferences.Set(nameof(Is24HourTimeFormat), value);
    }

    public static bool ShowOnlyVisibleEclipses
    {
        get => Preferences.Get(nameof(ShowOnlyVisibleEclipses), false);
        set => Preferences.Set(nameof(ShowOnlyVisibleEclipses), value);
    }

    public static bool RememberOpticsInputs
    {
        get => Preferences.Get(nameof(RememberOpticsInputs), false);
        set => Preferences.Set(nameof(RememberOpticsInputs), value);
    }

    public static string OpticsFocalLengthMm
    {
        get => Preferences.Get(nameof(OpticsFocalLengthMm), "50");
        set => Preferences.Set(nameof(OpticsFocalLengthMm), value);
    }

    public static string OpticsAperture
    {
        get => Preferences.Get(nameof(OpticsAperture), "8");
        set => Preferences.Set(nameof(OpticsAperture), value);
    }

    public static string OpticsSubjectDistanceMeters
    {
        get => Preferences.Get(nameof(OpticsSubjectDistanceMeters), "5");
        set => Preferences.Set(nameof(OpticsSubjectDistanceMeters), value);
    }

    public static string OpticsSensorFormat
    {
        get => Preferences.Get(nameof(OpticsSensorFormat), "Full frame");
        set => Preferences.Set(nameof(OpticsSensorFormat), value);
    }

    public static string OpticsImageWidthPixels
    {
        get => Preferences.Get(nameof(OpticsImageWidthPixels), "6000");
        set => Preferences.Set(nameof(OpticsImageWidthPixels), value);
    }

    public static string OpticsDeclinationDeg
    {
        get => Preferences.Get(nameof(OpticsDeclinationDeg), "0");
        set => Preferences.Set(nameof(OpticsDeclinationDeg), value);
    }

    public static string FuelConsumption
    {
        get => Preferences.Get(nameof(FuelConsumption), string.Empty);
        set => Preferences.Set(nameof(FuelConsumption), value);
    }

    public static string FuelConsumptionMode
    {
        get => Preferences.Get(nameof(FuelConsumptionMode), string.Empty);
        set => Preferences.Set(nameof(FuelConsumptionMode), value);
    }

    public static string FuelPrice
    {
        get => Preferences.Get(nameof(FuelPrice), string.Empty);
        set => Preferences.Set(nameof(FuelPrice), value);
    }
}
