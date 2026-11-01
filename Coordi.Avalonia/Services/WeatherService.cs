using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Compute.Core.Domain.Entities.Models.Weather;
using Compute.Core.Domain.Services.Weather;

namespace Coordi.Services;

internal static class WmoWeatherCodeMapper
{
    public static WeatherCondition Map(int wmoCode) => wmoCode switch
    {
        0 => WeatherCondition.Clear,
        1 or 2 => WeatherCondition.PartlyCloudy,
        3 => WeatherCondition.Cloudy,
        45 or 48 => WeatherCondition.Fog,
        51 or 53 or 55 or 56 or 57 => WeatherCondition.Drizzle,
        61 or 63 or 65 or 66 or 67 => WeatherCondition.Rain,
        71 or 73 or 75 or 77 => WeatherCondition.Snow,
        80 or 81 or 82 or 85 or 86 => WeatherCondition.Showers,
        95 or 96 or 99 => WeatherCondition.Thunderstorm,
        _ => WeatherCondition.Unknown,
    };
}

public sealed class WeatherService(HttpClient httpClient) : IWeatherService
{
    private const string BaseUrl = "https://api.open-meteo.com/v1/forecast";

    public async Task<WeatherForecast?> GetDailyForecastAsync(
        double latitude,
        double longitude,
        int days,
        CancellationToken cancellationToken = default)
    {
        if (days <= 0) return null;

        var url = BuildUrl(latitude, longitude, days);

        OpenMeteoResponse? payload;
        try
        {
            payload = await httpClient
                .GetFromJsonAsync<OpenMeteoResponse>(url, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return null;
        }

        return BuildForecast(payload, days);
    }

    private static string BuildUrl(double latitude, double longitude, int days)
    {
        var lat = latitude.ToString("0.######", CultureInfo.InvariantCulture);
        var lon = longitude.ToString("0.######", CultureInfo.InvariantCulture);

        return $"{BaseUrl}?latitude={lat}&longitude={lon}"
             + "&current=temperature_2m,weather_code"
             + "&daily=weather_code,temperature_2m_max,temperature_2m_min,cloud_cover_mean"
             + $"&forecast_days={days}"
             + "&timezone=auto";
    }

    private static WeatherForecast? BuildForecast(OpenMeteoResponse? payload, int days)
    {
        var daily = payload?.Daily;
        if (daily?.Time is null || daily.WeatherCode is null
            || daily.MaxTemperature is null || daily.MinTemperature is null)
        {
            return null;
        }

        var count = new[]
        {
            daily.Time.Count,
            daily.WeatherCode.Count,
            daily.MaxTemperature.Count,
            daily.MinTemperature.Count
        }.Min();

        if (count == 0) return null;

        var today = payload!.Current?.Time is { } currentTime
            ? DateOnly.FromDateTime(currentTime)
            : (DateOnly?)null;

        var unit = payload.DailyUnits?.MaxTemperature ?? "°C";
        var entries = new List<DailyForecast>(count);

        for (var i = 0; i < count; i++)
        {
            if (!DateOnly.TryParse(daily.Time[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                continue;
            }

            var currentTemp = today is { } t && t == date ? payload.Current?.Temperature : null;

            entries.Add(new DailyForecast(
                date,
                WmoWeatherCodeMapper.Map(daily.WeatherCode[i]),
                daily.MinTemperature[i],
                daily.MaxTemperature[i],
                currentTemp,
                daily.CloudCover is { } cloud && i < cloud.Count && cloud[i] is { } pct
                    ? (int)Math.Round(pct)
                    : null));
        }

        return entries.Count < days ? null : new WeatherForecast(unit, entries);
    }

    private sealed class OpenMeteoResponse
    {
        [JsonPropertyName("current")] public CurrentBlock? Current { get; init; }
        [JsonPropertyName("daily")] public DailyBlock? Daily { get; init; }
        [JsonPropertyName("daily_units")] public DailyUnitsBlock? DailyUnits { get; init; }
    }

    private sealed class CurrentBlock
    {
        [JsonPropertyName("time")] public DateTime? Time { get; init; }
        [JsonPropertyName("temperature_2m")] public double? Temperature { get; init; }
    }

    private sealed class DailyBlock
    {
        [JsonPropertyName("time")] public IReadOnlyList<string>? Time { get; init; }
        [JsonPropertyName("weather_code")] public IReadOnlyList<int>? WeatherCode { get; init; }
        [JsonPropertyName("temperature_2m_max")] public IReadOnlyList<double>? MaxTemperature { get; init; }
        [JsonPropertyName("temperature_2m_min")] public IReadOnlyList<double>? MinTemperature { get; init; }
        [JsonPropertyName("cloud_cover_mean")] public IReadOnlyList<double?>? CloudCover { get; init; }
    }

    private sealed class DailyUnitsBlock
    {
        [JsonPropertyName("temperature_2m_max")] public string? MaxTemperature { get; init; }
    }
}
