using System.Collections.Concurrent;
using System.Text.Json;

namespace Coordi.Shared.Helpers;

/// <summary>
/// Cross-platform persistent key-value store for app settings.
/// Backed by a JSON file in the application's local data folder.
/// </summary>
public static class Preferences
{
    private static readonly string StoragePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Coordi",
        "preferences.json");

    private static readonly ConcurrentDictionary<string, string> Cache = new();
    private static readonly object FileLock = new();

    static Preferences()
    {
        Load();
    }

    private static void Load()
    {
        try
        {
            if (File.Exists(StoragePath))
            {
                var json = File.ReadAllText(StoragePath);
                var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                if (dict != null)
                {
                    foreach (var kvp in dict)
                    {
                        Cache[kvp.Key] = kvp.Value;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load preferences: {ex}");
        }
    }

    private static void Save()
    {
        try
        {
            lock (FileLock)
            {
                var dir = Path.GetDirectoryName(StoragePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var dict = new Dictionary<string, string>(Cache);
                var json = JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(StoragePath, json);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to save preferences: {ex}");
        }
    }

    public static T Get<T>(string key, T defaultValue)
    {
        if (Cache.TryGetValue(key, out var raw))
        {
            try
            {
                if (typeof(T) == typeof(string))
                {
                    return (T)(object)raw;
                }
                if (typeof(T).IsEnum)
                {
                    if (Enum.TryParse(typeof(T), raw, true, out var parsed))
                    {
                        return (T)parsed!;
                    }
                }
                return (T)Convert.ChangeType(raw, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }

        return defaultValue;
    }

    public static void Set<T>(string key, T value)
    {
        if (value is null)
        {
            Remove(key);
            return;
        }

        Cache[key] = value.ToString() ?? string.Empty;
        Save();
    }

    public static bool ContainsKey(string key) => Cache.ContainsKey(key);

    public static void Remove(string key)
    {
        if (Cache.TryRemove(key, out _))
        {
            Save();
        }
    }

    public static void Clear()
    {
        Cache.Clear();
        Save();
    }

    public static class Default
    {
        public static T Get<T>(string key, T defaultValue) => Preferences.Get(key, defaultValue);
        public static void Set<T>(string key, T value) => Preferences.Set(key, value);
        public static bool ContainsKey(string key) => Preferences.ContainsKey(key);
        public static void Remove(string key) => Preferences.Remove(key);
        public static void Clear() => Preferences.Clear();
    }
}
