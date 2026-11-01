using Compute.Core.Common.Results;
using Compute.Core.Domain.Entities.Models;
using Compute.Core.Domain.Errors;
using Compute.Core.Domain.Services;
using Location = Compute.Core.Domain.Entities.Models.Location;

namespace Coordi.Services;

public class GPSLocationService : IDeviceLocationProvider, IDeviceLocationTracker
{
    private readonly ILocationService _locationService;
    private Location? _deviceLocation;
    private bool _isListening;
    private System.Threading.Timer? _tripSimulationTimer;

    public GPSLocationService(ILocationService locationService)
    {
        _locationService = locationService;
    }

    public Location? DeviceLocation => _deviceLocation;

    public bool IsGettingDeviceLocation { get; private set; }

    public event EventHandler<DeviceLocationChangedEventArgs>? DeviceLocationChanged;
    public event EventHandler<DeviceLocationUpdate>? DeviceLocationUpdated;
    public event EventHandler<DeviceLocationListeningFailure>? DeviceLocationListeningFailed;

    public Task WaitForPendingFixAsync() => Task.CompletedTask;

    public async Task<Result<Location, FaultCode>> GetDeviceGeoLocation()
    {
        var fix = await FetchDeviceGeoLocationAsync();
        if (fix.IsSuccessful && fix.Value is not null)
        {
            PublishDeviceLocation(fix.Value);
        }
        return fix;
    }

    public async Task<Result<Location, FaultCode>> FetchDeviceGeoLocationAsync()
    {
        IsGettingDeviceLocation = true;
        try
        {
            double lat = 48.8566;
            double lon = 2.3522;
            var loc = await _locationService.GetLocationFromCoordinates(lat, lon);
            return loc;
        }
        catch
        {
            return FaultCode.DeviceLocationUnavailable;
        }
        finally
        {
            IsGettingDeviceLocation = false;
        }
    }

    public void PublishDeviceLocation(Location position)
    {
        var prev = _deviceLocation;
        _deviceLocation = position;
        DeviceLocationChanged?.Invoke(this, new DeviceLocationChangedEventArgs(prev, position));
    }

    public Task<Result<bool, FaultCode>> StartListeningForDeviceGeoLocation(bool backgroundCapable = false)
    {
        _isListening = true;
        _tripSimulationTimer = new System.Threading.Timer(_ =>
        {
            if (!_isListening) return;
            var update = new DeviceLocationUpdate(
                latitude: _deviceLocation?.Latitude ?? 48.8566,
                longitude: _deviceLocation?.Longitude ?? 2.3522,
                speed: 0,
                course: 0,
                accuracy: 5,
                verticalAccuracy: 5,
                altitude: 50,
                timestamp: DateTimeOffset.UtcNow);
            DeviceLocationUpdated?.Invoke(this, update);
        }, null, 1000, 2000);

        return Task.FromResult<Result<bool, FaultCode>>(true);
    }

    public Result<bool, FaultCode> StopListeningForDeviceLocation()
    {
        _isListening = false;
        _tripSimulationTimer?.Dispose();
        _tripSimulationTimer = null;
        return true;
    }
}
