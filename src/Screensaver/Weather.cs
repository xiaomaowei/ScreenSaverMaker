using System.Net.Http;
using System.Text.Json;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Screensaver;
public interface IWeatherProvider
{
    Task<IReadOnlyList<LocationResult>> SearchLocationsAsync(string query, string apiKey, CancellationToken cancellationToken);
    Task<WeatherResult> GetCurrentWeatherAsync(double latitude, double longitude, string apiKey, WeatherUnits units, CancellationToken cancellationToken);
}
public sealed class OpenWeatherProvider(HttpClient client) : IWeatherProvider
{
    public async Task<IReadOnlyList<LocationResult>> SearchLocationsAsync(string query,string apiKey,CancellationToken ct)
    { var url=$"https://api.openweathermap.org/geo/1.0/direct?q={Uri.EscapeDataString(query)}&limit=5&appid={Uri.EscapeDataString(apiKey)}"; using var doc=JsonDocument.Parse(await client.GetStringAsync(url,ct)); return doc.RootElement.EnumerateArray().Select(x=>new LocationResult(x.GetProperty("name").GetString()??"",x.TryGetProperty("country",out var c)?c.GetString()??"":"",x.GetProperty("lat").GetDouble(),x.GetProperty("lon").GetDouble())).ToList(); }
    public async Task<WeatherResult> GetCurrentWeatherAsync(double lat,double lon,string apiKey,WeatherUnits units,CancellationToken ct)
    { var u=units==WeatherUnits.Metric?"metric":"imperial"; var url=$"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&units={u}&appid={Uri.EscapeDataString(apiKey)}"; using var doc=JsonDocument.Parse(await client.GetStringAsync(url,ct)); var main=doc.RootElement.GetProperty("main"); var w=doc.RootElement.GetProperty("weather")[0]; return new WeatherResult(w.GetProperty("description").GetString()??"",main.GetProperty("temp").GetDouble(),main.GetProperty("feels_like").GetDouble(),w.GetProperty("icon").GetString()??""); }
}
