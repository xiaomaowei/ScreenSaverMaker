using System.IO;
using System.Net.Http;
using System.Text.Json;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Screensaver;
internal sealed class WeatherCacheService(string id)
{
    private string Path => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VideoScreensaverBuilder","Weather",id,"current-weather.json");
    public async Task<WeatherResult?> GetAsync(ScreensaverSettings settings,string apiKey,CancellationToken ct)
    { var cached=Read(); if(cached is not null && DateTimeOffset.UtcNow-cached.Value.saved < TimeSpan.FromMinutes(settings.WeatherRefreshMinutes))return cached.Value.weather; if(string.IsNullOrWhiteSpace(apiKey)||string.IsNullOrWhiteSpace(settings.LocationName))return cached?.weather; try { var weather=await new OpenWeatherProvider(new HttpClient()).GetCurrentWeatherAsync(settings.Latitude,settings.Longitude,apiKey,settings.WeatherUnits,ct); Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!); await File.WriteAllTextAsync(Path,JsonSerializer.Serialize(new Cache(DateTimeOffset.UtcNow,weather)),ct); return weather; } catch { return cached?.weather; } }
    private (DateTimeOffset saved,WeatherResult weather)? Read() { try { if(!File.Exists(Path))return null; var v=JsonSerializer.Deserialize<Cache>(File.ReadAllText(Path)); return v is null?null:(v.Saved,v.Weather); } catch{return null;} } private sealed record Cache(DateTimeOffset Saved,WeatherResult Weather);
}
