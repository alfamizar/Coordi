using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compute.Core.Domain.Services;
using Coordi.Shared.ViewModels;

namespace Coordi.Features.SpeedAndDistance;

public partial class SpeedAndDistanceViewModel : BaseViewModel
{
    private readonly IDeviceLocationTracker _tracker;
    private DateTime? _tripStartTime;
    private System.Threading.Timer? _timer;

    [ObservableProperty]
    private bool _isRecording;

    public string ToggleButtonText => IsRecording ? "Stop Recording" : "Start Recording";

    partial void OnIsRecordingChanged(bool value)
    {
        OnPropertyChanged(nameof(ToggleButtonText));
    }

    [ObservableProperty]
    private string _currentSpeedText = "0.0";

    [ObservableProperty]
    private string _speedUnitText = "km/h";

    [ObservableProperty]
    private string _maxSpeedText = "0.0";

    [ObservableProperty]
    private string _avgSpeedText = "0.0";

    [ObservableProperty]
    private string _distanceText = "0.0 km";

    [ObservableProperty]
    private string _elapsedTimeText = "00:00:00";

    [ObservableProperty]
    private string _elevationText = "0 m";

    public SpeedAndDistanceViewModel(
        ViewModelServices services,
        IDeviceLocationTracker tracker)
        : base(services)
    {
        _tracker = tracker;
        _tracker.DeviceLocationUpdated += OnLocationUpdated;
    }

    [RelayCommand]
    private async Task ToggleRecording()
    {
        if (IsRecording)
        {
            _tracker.StopListeningForDeviceLocation();
            _timer?.Dispose();
            _timer = null;
            IsRecording = false;
        }
        else
        {
            var res = await _tracker.StartListeningForDeviceGeoLocation(true);
            if (res.IsSuccessful)
            {
                IsRecording = true;
                _tripStartTime = DateTime.UtcNow;
                _timer = new System.Threading.Timer(_ => UpdateTimer(), null, 1000, 1000);
            }
        }
    }

    private void UpdateTimer()
    {
        if (_tripStartTime is null) return;
        var elapsed = DateTime.UtcNow - _tripStartTime.Value;
        ElapsedTimeText = $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
    }

    private void OnLocationUpdated(object? sender, DeviceLocationUpdate update)
    {
        double kmh = (update.Speed ?? 0) * 3.6;
        CurrentSpeedText = $"{kmh:F1}";
        if (update.Altitude.HasValue)
        {
            ElevationText = $"{update.Altitude.Value:F0} m";
        }
    }
}
