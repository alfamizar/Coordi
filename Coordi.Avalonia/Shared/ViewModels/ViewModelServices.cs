using Compute.Core.Domain.Services;
using Coordi.Shared.Abstractions.Navigation;

namespace Coordi.Shared.ViewModels;

public sealed class ViewModelServices(
    INavigationService navigation,
    ILocationSelection selection,
    IDeviceLocationProvider device)
{
    public INavigationService Navigation { get; } = navigation;
    public ILocationSelection Selection { get; } = selection;
    public IDeviceLocationProvider Device { get; } = device;
}
