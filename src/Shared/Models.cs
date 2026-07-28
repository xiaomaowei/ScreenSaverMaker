namespace VideoScreensaverBuilder.Shared;

public sealed record ScreensaverManifest(int SchemaVersion, string ScreenSaverId, string ProductName,
    string VideoResourceName, string VideoSha256, string DisplayMode = "cover", bool Loop = true,
    bool ExitOnMouseMove = true, bool ExitOnMouseClick = true, bool ExitOnKeyPress = true);

public enum WeatherUnits { Metric, Imperial }
public sealed record LocationResult(string Name, string Country, double Latitude, double Longitude)
{ public override string ToString() => $"{Name}, {Country}"; }
public sealed record WeatherResult(string Description, double Temperature, double FeelsLike, string IconCode);
public sealed class ScreensaverSettings
{
    public bool ShowClock { get; set; } = true; public bool ShowDate { get; set; } = true; public bool ShowWeather { get; set; }
    public bool Use24HourTime { get; set; } = true; public string OverlayPosition { get; set; } = "TopRight";
    public string OverlayFontFamily { get; set; } = "Segoe UI"; public double OverlayFontSize { get; set; } = 32; public double OverlayTextOpacity { get; set; } = 1.0;
    public string DisplayDeviceName { get; set; } = "";
    public string LocationName { get; set; } = ""; public double Latitude { get; set; } public double Longitude { get; set; }
    public WeatherUnits WeatherUnits { get; set; } = WeatherUnits.Metric; public int WeatherRefreshMinutes { get; set; } = 30;
}
