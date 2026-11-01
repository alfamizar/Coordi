using CommunityToolkit.Mvvm.ComponentModel;
using Compute.Core.Domain.Entities.Models.Distance;
using Compute.Core.Domain.Entities.Models.Speed;
using Coordi.Shared.Helpers;
using Coordi.Shared.Theming;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.Settings;

public partial class SettingsViewModel : BaseViewModel
{
    private readonly ThemeManager _themeManager;

    [ObservableProperty]
    private AppThemeId _selectedTheme;

    [ObservableProperty]
    private DistanceType _selectedDistanceType;

    [ObservableProperty]
    private SpeedType _selectedSpeedType;

    [ObservableProperty]
    private bool _is24HourTime;

    public string AppVersion => AppMetadata.Version;

    public List<AppThemeId> Themes { get; } =
    [
        AppThemeId.System,
        AppThemeId.Ocean,
        AppThemeId.Blossom,
        AppThemeId.Midnight,
        AppThemeId.Ember
    ];

    public List<DistanceType> DistanceTypes { get; } =
    [
        DistanceType.Kilometers,
        DistanceType.Miles,
        DistanceType.NauticalMiles
    ];

    public List<SpeedType> SpeedTypes { get; } =
    [
        SpeedType.KilometersPerHour,
        SpeedType.MilesPerHour,
        SpeedType.MetersPerSecond
    ];

    public SettingsViewModel(ViewModelServices services, ThemeManager themeManager)
        : base(services)
    {
        _themeManager = themeManager;
        _selectedTheme = Coordi.Shared.Helpers.Settings.ThemeId;
        _selectedDistanceType = Coordi.Shared.Helpers.Settings.DistanceType;
        _selectedSpeedType = Coordi.Shared.Helpers.Settings.SpeedType;
        _is24HourTime = Coordi.Shared.Helpers.Settings.Is24HourTimeFormat;
    }

    partial void OnSelectedThemeChanged(AppThemeId value)
    {
        Coordi.Shared.Helpers.Settings.ThemeId = value;
        _themeManager.ApplyTheme();
    }

    partial void OnSelectedDistanceTypeChanged(DistanceType value)
    {
        Coordi.Shared.Helpers.Settings.DistanceType = value;
    }

    partial void OnSelectedSpeedTypeChanged(SpeedType value)
    {
        Coordi.Shared.Helpers.Settings.SpeedType = value;
    }

    partial void OnIs24HourTimeChanged(bool value)
    {
        Coordi.Shared.Helpers.Settings.Is24HourTimeFormat = value;
    }
}
