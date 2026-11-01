using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;
using Coordi.Shared.Helpers;

namespace Coordi.Shared.Theming;

public class ThemeManager
{
    public event Action? ThemeChanged;

    public AppThemeId CurrentThemeId
    {
        get => Settings.ThemeId;
        set
        {
            if (Settings.ThemeId != value)
            {
                Settings.ThemeId = value;
                ApplyTheme();
            }
        }
    }

    public void ApplyTheme()
    {
        var app = Application.Current;
        if (app == null) return;

        var themeId = Settings.ThemeId;
        var isSystemDark = app.ActualThemeVariant == ThemeVariant.Dark;
        var palette = AppThemes.For(themeId, isSystemDark);

        app.RequestedThemeVariant = palette.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;

        SetResource("ThemePrimary", palette.Primary);
        SetResource("ThemeOnPrimary", palette.OnPrimary);
        SetResource("ThemePrimaryVariant", palette.PrimaryVariant);
        SetResource("ThemeSecondary", palette.Secondary);
        SetResource("ThemeOnSecondary", palette.OnSecondary);
        SetResource("ThemeBackground", palette.Background);
        SetResource("ThemeOnBackground", palette.OnBackground);
        SetResource("ThemeSurface", palette.Surface);
        SetResource("ThemeOnSurface", palette.OnSurface);
        SetResource("ThemeOutline", palette.Outline);
        SetResource("ThemeError", palette.Error);
        SetResource("ThemeOnError", palette.OnError);
        SetResource("ThemeHeaderBackground", palette.HeaderBackground);
        SetResource("ThemeMutedSurface", palette.MutedSurface);
        SetResource("ThemeAccentStrong", palette.AccentStrong);

        SetBrushResource("ThemePrimaryBrush", palette.Primary);
        SetBrushResource("ThemeOnPrimaryBrush", palette.OnPrimary);
        SetBrushResource("ThemePrimaryVariantBrush", palette.PrimaryVariant);
        SetBrushResource("ThemeSecondaryBrush", palette.Secondary);
        SetBrushResource("ThemeOnSecondaryBrush", palette.OnSecondary);
        SetBrushResource("ThemeBackgroundBrush", palette.Background);
        SetBrushResource("ThemeOnBackgroundBrush", palette.OnBackground);
        SetBrushResource("ThemeSurfaceBrush", palette.Surface);
        SetBrushResource("ThemeOnSurfaceBrush", palette.OnSurface);
        SetBrushResource("ThemeOutlineBrush", palette.Outline);
        SetBrushResource("ThemeErrorBrush", palette.Error);
        SetBrushResource("ThemeOnErrorBrush", palette.OnError);
        SetBrushResource("ThemeHeaderBackgroundBrush", palette.HeaderBackground);
        SetBrushResource("ThemeMutedSurfaceBrush", palette.MutedSurface);
        SetBrushResource("ThemeAccentStrongBrush", palette.AccentStrong);

        ThemeChanged?.Invoke();
    }

    private static void SetResource(string key, Color color)
    {
        Application.Current!.Resources[key] = color;
    }

    private static void SetBrushResource(string key, Color color)
    {
        Application.Current!.Resources[key] = new SolidColorBrush(color);
    }
}
