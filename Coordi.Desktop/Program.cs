using Avalonia;

namespace Coordi.Desktop;

sealed class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<Coordi.App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
