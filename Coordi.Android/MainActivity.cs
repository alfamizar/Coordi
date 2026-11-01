using Android.App;
using Android.Content.PM;
using Avalonia.Android;

namespace Coordi.Android;

[Activity(
    Label = "Coordi",
    Theme = "@android:style/Theme.DeviceDefault.NoActionBar",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}