using Compute.Core.Domain.Services;

namespace Coordi.Services;

public class PermissionGateService : IPermissionGateService
{
    public bool? LastKnownLocationPermissionGranted { get; private set; } = true;

    public event EventHandler<bool>? LocationPermissionStateChanged;

    public Task<bool> RefreshLocationPermissionState()
    {
        LastKnownLocationPermissionGranted = true;
        LocationPermissionStateChanged?.Invoke(this, true);
        return Task.FromResult(true);
    }
}