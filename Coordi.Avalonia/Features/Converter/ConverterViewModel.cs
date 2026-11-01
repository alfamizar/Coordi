using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Astro;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.Converter;

public partial class ConverterViewModel : BaseViewModel
{
    [ObservableProperty]
    private double _latitude = 48.8566;

    [ObservableProperty]
    private double _longitude = 2.3522;

    [ObservableProperty]
    private string _decimalDegreesText = string.Empty;

    [ObservableProperty]
    private string _dmsText = string.Empty;

    [ObservableProperty]
    private string _ddmText = string.Empty;

    [ObservableProperty]
    private string _utmText = string.Empty;

    [ObservableProperty]
    private string _mgrsText = string.Empty;

    public ConverterViewModel(ViewModelServices services) : base(services)
    {
        ConvertCoordinates();
    }

    [RelayCommand]
    public void ConvertCoordinates()
    {
        DecimalDegreesText = $"{Latitude:F6}°, {Longitude:F6}°";

        // DMS conversion
        DmsText = $"{ToDms(Latitude, true)}, {ToDms(Longitude, false)}";

        // DDM conversion
        DdmText = $"{ToDdm(Latitude, true)}, {ToDdm(Longitude, false)}";

        // UTM & MGRS
        try
        {
            if (Latitude >= -80.0 && Latitude <= 84.0)
            {
                var utm = GridReference.ToUtm(Latitude, Longitude);
                UtmText = utm.Format();

                var mgrs = GridReference.ToMgrs(Latitude, Longitude);
                MgrsText = mgrs.Format();
            }
            else
            {
                UtmText = "Outside UTM range";
                MgrsText = "Outside MGRS range";
            }
        }
        catch
        {
            UtmText = "N/A";
            MgrsText = "N/A";
        }
    }

    private static string ToDms(double val, bool isLat)
    {
        char dir = isLat ? (val >= 0 ? 'N' : 'S') : (val >= 0 ? 'E' : 'W');
        double abs = Math.Abs(val);
        int deg = (int)abs;
        double remMin = (abs - deg) * 60.0;
        int min = (int)remMin;
        double sec = (remMin - min) * 60.0;
        return $"{deg}° {min}' {sec:F1}\" {dir}";
    }

    private static string ToDdm(double val, bool isLat)
    {
        char dir = isLat ? (val >= 0 ? 'N' : 'S') : (val >= 0 ? 'E' : 'W');
        double abs = Math.Abs(val);
        int deg = (int)abs;
        double min = (abs - deg) * 60.0;
        return $"{deg}° {min:F3}' {dir}";
    }
}
