using Avalonia.Media;

namespace Coordi.Shared.Theming;

public sealed record ThemePalette(
    bool IsDark,
    Color Primary,
    Color OnPrimary,
    Color PrimaryVariant,
    Color Secondary,
    Color OnSecondary,
    Color Background,
    Color OnBackground,
    Color Surface,
    Color OnSurface,
    Color Outline,
    Color Error,
    Color OnError,
    Color HeaderBackground,
    Color MutedSurface,
    Color AccentStrong)
{
    public Color StatusBar => HeaderBackground;
    public Color NavigationBar => HeaderBackground;
}
