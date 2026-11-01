using Compute.Core.Domain.Entities.Models;
using Compute.Core.Repository;
using Coordi.Shared.Helpers;

namespace Coordi.Services;

public sealed class PreferencesLocationSelectionStore : ILocationSelectionStore
{
    private const string SelectedLocationIdKey = "selected_location_id";
    private const string HasUserChosenKey = "HasUserSetLocation";
    private const string LastDeviceLatitudeKey = "last_device_latitude";
    private const string LastDeviceLongitudeKey = "last_device_longitude";

    public int? SelectedLocationId
    {
        get
        {
            var id = Preferences.Default.Get(SelectedLocationIdKey, -1);
            return id > 0 ? id : null;
        }
        set
        {
            if (value is int id && id > 0)
            {
                Preferences.Default.Set(SelectedLocationIdKey, id);
            }
            else
            {
                Preferences.Default.Remove(SelectedLocationIdKey);
            }
        }
    }

    public bool HasUserChosen
    {
        get => Preferences.Default.Get(HasUserChosenKey, false);
        set => Preferences.Default.Set(HasUserChosenKey, value);
    }

    public GeoPoint? LastDevicePosition
    {
        get
        {
            if (!Preferences.Default.ContainsKey(LastDeviceLatitudeKey) ||
                !Preferences.Default.ContainsKey(LastDeviceLongitudeKey))
            {
                return null;
            }

            return new GeoPoint(
                Preferences.Default.Get(LastDeviceLatitudeKey, 0.0),
                Preferences.Default.Get(LastDeviceLongitudeKey, 0.0));
        }
        set
        {
            if (value is { } position)
            {
                Preferences.Default.Set(LastDeviceLatitudeKey, position.Latitude);
                Preferences.Default.Set(LastDeviceLongitudeKey, position.Longitude);
            }
            else
            {
                Preferences.Default.Remove(LastDeviceLatitudeKey);
                Preferences.Default.Remove(LastDeviceLongitudeKey);
            }
        }
    }
}
