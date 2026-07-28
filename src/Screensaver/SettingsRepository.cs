using Microsoft.Win32;
using System.Globalization;
using System.Security.Cryptography;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Screensaver;
internal sealed class SettingsRepository(string id)
{
    private string Path => $"Software\\VideoScreensaverBuilder\\{id}";
    public ScreensaverSettings Load()
    {
        using var key=Registry.CurrentUser.OpenSubKey(Path); var s=new ScreensaverSettings(); if(key is null)return s;
        s.ShowClock=ReadBool(key,"ShowClock",true); s.ShowDate=ReadBool(key,"ShowDate",true); s.ShowWeather=ReadBool(key,"ShowWeather",false); s.Use24HourTime=ReadBool(key,"Use24HourTime",true);
        s.OverlayPosition=(string?)key.GetValue("OverlayPosition")??"TopRight"; s.OverlayFontFamily=(string?)key.GetValue("OverlayFontFamily")??"Segoe UI"; s.OverlayFontSize=ReadDouble(key,"OverlayFontSize",32); s.OverlayTextOpacity=ReadDouble(key,"OverlayTextOpacity",1); s.DisplayDeviceName=(string?)key.GetValue("DisplayDeviceName")??""; s.LocationName=(string?)key.GetValue("LocationName")??""; s.Latitude=ReadDouble(key,"Latitude",0); s.Longitude=ReadDouble(key,"Longitude",0); s.WeatherUnits=(WeatherUnits)(ReadInt(key,"WeatherUnits",0)); s.WeatherRefreshMinutes=ReadInt(key,"WeatherRefreshMinutes",30); return s;
    }
    public void Save(ScreensaverSettings s, string apiKey)
    { using var key=Registry.CurrentUser.CreateSubKey(Path); key.SetValue("ShowClock",s.ShowClock?1:0); key.SetValue("ShowDate",s.ShowDate?1:0); key.SetValue("ShowWeather",s.ShowWeather?1:0); key.SetValue("Use24HourTime",s.Use24HourTime?1:0); key.SetValue("OverlayPosition",s.OverlayPosition); key.SetValue("OverlayFontFamily",s.OverlayFontFamily); key.SetValue("OverlayFontSize",FormatNumber(s.OverlayFontSize)); key.SetValue("OverlayTextOpacity",FormatNumber(s.OverlayTextOpacity)); key.SetValue("DisplayDeviceName",s.DisplayDeviceName); key.SetValue("LocationName",s.LocationName); key.SetValue("Latitude",FormatNumber(s.Latitude)); key.SetValue("Longitude",FormatNumber(s.Longitude)); key.SetValue("WeatherUnits",(int)s.WeatherUnits); key.SetValue("WeatherRefreshMinutes",s.WeatherRefreshMinutes); if(!string.IsNullOrWhiteSpace(apiKey)) key.SetValue("EncryptedOpenWeatherApiKey",Convert.ToBase64String(ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(apiKey),null,DataProtectionScope.CurrentUser))); }
    public string GetApiKey() { try { using var key=Registry.CurrentUser.OpenSubKey(Path); var encrypted=key?.GetValue("EncryptedOpenWeatherApiKey") as string; return string.IsNullOrEmpty(encrypted)?"":System.Text.Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(encrypted),null,DataProtectionScope.CurrentUser)); } catch { return ""; } }
    private static bool ReadBool(RegistryKey k,string n,bool d)=>(int?)k.GetValue(n) is int v?v!=0:d; private static int ReadInt(RegistryKey k,string n,int d)=>(int?)k.GetValue(n)??d;
    private static string FormatNumber(double value) => value.ToString(CultureInfo.InvariantCulture);
    private static double ReadDouble(RegistryKey k,string n,double d)
    {
        var value=k.GetValue(n); if(value is null)return d; var text=Convert.ToString(value,CultureInfo.InvariantCulture);
        return double.TryParse(text,NumberStyles.Float,CultureInfo.InvariantCulture,out var parsed) || double.TryParse(text,NumberStyles.Float,CultureInfo.CurrentCulture,out parsed) ? parsed : d;
    }
}
