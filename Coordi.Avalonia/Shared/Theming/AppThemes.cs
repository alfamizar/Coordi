using Avalonia.Media;

namespace Coordi.Shared.Theming;

public static class AppThemes
{
    public static readonly ThemePalette Ocean = new(
        IsDark: false,
        Primary: Color.Parse("#0071AE"),
        OnPrimary: Colors.White,
        PrimaryVariant: Color.Parse("#00609A"),
        Secondary: Color.Parse("#89CFF3"),
        OnSecondary: Colors.Black,
        Background: Colors.White,
        OnBackground: Color.Parse("#212121"),
        Surface: Color.Parse("#CDF5FD"),
        OnSurface: Color.Parse("#212121"),
        Outline: Color.Parse("#89CFF3"),
        Error: Color.Parse("#B00020"),
        OnError: Colors.White,
        HeaderBackground: Color.Parse("#0071AE"),
        MutedSurface: Color.Parse("#89CFF3"),
        AccentStrong: Color.Parse("#00609A"));

    public static readonly ThemePalette Blossom = new(
        IsDark: false,
        Primary: Color.Parse("#DB2777"),
        OnPrimary: Colors.White,
        PrimaryVariant: Color.Parse("#A81B5C"),
        Secondary: Color.Parse("#A5D6A7"),
        OnSecondary: Color.Parse("#14321A"),
        Background: Color.Parse("#FFF7FB"),
        OnBackground: Color.Parse("#212121"),
        Surface: Color.Parse("#E4F7E2"),
        OnSurface: Color.Parse("#212121"),
        Outline: Color.Parse("#8FCB92"),
        Error: Color.Parse("#B00020"),
        OnError: Colors.White,
        HeaderBackground: Color.Parse("#DB2777"),
        MutedSurface: Color.Parse("#A5D6A7"),
        AccentStrong: Color.Parse("#A81B5C"));

    public static readonly ThemePalette Midnight = new(
        IsDark: true,
        Primary: Color.Parse("#FF1E56"),
        OnPrimary: Colors.Black,
        PrimaryVariant: Color.Parse("#CC1845"),
        Secondary: Color.Parse("#FFAC41"),
        OnSecondary: Colors.Black,
        Background: Colors.Black,
        OnBackground: Colors.White,
        Surface: Color.Parse("#323232"),
        OnSurface: Colors.White,
        Outline: Color.Parse("#4A4A4A"),
        Error: Color.Parse("#FF8A80"),
        OnError: Colors.Black,
        HeaderBackground: Color.Parse("#323232"),
        MutedSurface: Color.Parse("#404040"),
        AccentStrong: Color.Parse("#FF7A96"));

    public static readonly ThemePalette Ember = new(
        IsDark: true,
        Primary: Color.Parse("#FF9500"),
        OnPrimary: Color.Parse("#1C1C1E"),
        PrimaryVariant: Color.Parse("#AD5C00"),
        Secondary: Color.Parse("#2C2C2E"),
        OnSecondary: Colors.White,
        Background: Color.Parse("#121316"),
        OnBackground: Colors.White,
        Surface: Color.Parse("#1C1C1E"),
        OnSurface: Colors.White,
        Outline: Color.Parse("#2C2C2E"),
        Error: Color.Parse("#FF3B30"),
        OnError: Colors.White,
        HeaderBackground: Color.Parse("#1C1C1E"),
        MutedSurface: Color.Parse("#2C2C2E"),
        AccentStrong: Color.Parse("#FF8800"));

    public static ThemePalette For(AppThemeId id, bool isSystemDark = false) => id switch
    {
        AppThemeId.Ocean => Ocean,
        AppThemeId.Blossom => Blossom,
        AppThemeId.Midnight => Midnight,
        AppThemeId.Ember => Ember,
        _ => isSystemDark ? Midnight : Ocean,
    };
}
