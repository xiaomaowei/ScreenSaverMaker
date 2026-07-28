using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Screensaver;
public partial class SettingsWindow : Window
{
    private readonly SettingsRepository _repository; private readonly ScreensaverSettings _settings; private LocationResult? _selectedLocation;
    public SettingsWindow(ScreensaverManifest manifest)
    {
        InitializeComponent(); Icon=WindowIcon.Application(); ShowInTaskbar=true; Title=$"{manifest.ProductName} Settings"; _repository=new SettingsRepository(manifest.ScreenSaverId); _settings=_repository.Load();
        ShowClock.IsChecked=_settings.ShowClock; ShowDate.IsChecked=_settings.ShowDate; ShowWeather.IsChecked=_settings.ShowWeather; TwentyFour.IsChecked=_settings.Use24HourTime; Twelve.IsChecked=!_settings.Use24HourTime;
        Position.SelectedIndex=IndexOf(new[]{"TopLeft","TopRight","BottomLeft","BottomRight"},_settings.OverlayPosition); FontPicker.SelectedIndex=IndexOf(new[]{"Segoe UI","Arial","Consolas","Times New Roman"},_settings.OverlayFontFamily); OverlayFontSize.Value=_settings.OverlayFontSize; TextOpacity.Value=_settings.OverlayTextOpacity; Units.SelectedIndex=_settings.WeatherUnits==WeatherUnits.Metric?0:1; Location.Text=_settings.LocationName;
        DisplayPicker.Items.Add(new DisplayOption("", "All screens")); foreach(var screen in System.Windows.Forms.Screen.AllScreens) DisplayPicker.Items.Add(new DisplayOption(screen.DeviceName, $"{screen.DeviceName} ({screen.Bounds.Width} × {screen.Bounds.Height}){(screen.Primary ? " - Primary" : "")}"));
        DisplayPicker.SelectedItem=DisplayPicker.Items.Cast<DisplayOption>().FirstOrDefault(option=>option.DeviceName==_settings.DisplayDeviceName)??DisplayPicker.Items[0];
    }
    private static int IndexOf(string[] values,string value) { var i=Array.IndexOf(values,value); return i<0?0:i; }
    private void FontSize_Changed(object sender,RoutedPropertyChangedEventArgs<double> e) { if(FontSizeValue is not null) FontSizeValue.Text=$"{e.NewValue:0}px"; }
    private void TextOpacity_Changed(object sender,RoutedPropertyChangedEventArgs<double> e) { if(OpacityValue is not null) OpacityValue.Text=$"{e.NewValue:P0}"; }
    private async void Search_Click(object sender,RoutedEventArgs e)
    {
        var query=Location.Text.Trim(); var key=string.IsNullOrWhiteSpace(ApiKey.Password)?_repository.GetApiKey():ApiKey.Password;
        if(string.IsNullOrWhiteSpace(query)||string.IsNullOrWhiteSpace(key)){ SearchStatus.Text="Enter a location and OpenWeather API key first."; return; }
        SearchButton.IsEnabled=false; SearchStatus.Text="Searching OpenWeather…"; try { var results=await new OpenWeatherProvider(new HttpClient()).SearchLocationsAsync(query,key,CancellationToken.None); LocationResults.ItemsSource=results; LocationResults.SelectedIndex=results.Count>0?0:-1; SearchStatus.Text=results.Count==0?"No matching locations found.":"Choose the matching location."; } catch { SearchStatus.Text="Location search failed. Check the API key and network connection."; } finally { SearchButton.IsEnabled=true; }
    }
    private void LocationResults_Changed(object sender,SelectionChangedEventArgs e) { _selectedLocation=LocationResults.SelectedItem as LocationResult; if(_selectedLocation is not null) Location.Text=_selectedLocation.ToString(); }
    private void Save_Click(object sender,RoutedEventArgs e)
    {
        _settings.ShowClock=ShowClock.IsChecked==true; _settings.ShowDate=ShowDate.IsChecked==true; _settings.ShowWeather=ShowWeather.IsChecked==true; _settings.Use24HourTime=TwentyFour.IsChecked==true; _settings.OverlayPosition=ValueOf(Position); _settings.OverlayFontFamily=ValueOf(FontPicker); _settings.OverlayFontSize=OverlayFontSize.Value; _settings.OverlayTextOpacity=TextOpacity.Value; _settings.WeatherUnits=Units.SelectedIndex==0?WeatherUnits.Metric:WeatherUnits.Imperial; _settings.DisplayDeviceName=(DisplayPicker.SelectedItem as DisplayOption)?.DeviceName??"";
        if(_selectedLocation is not null) { _settings.LocationName=_selectedLocation.ToString(); _settings.Latitude=_selectedLocation.Latitude; _settings.Longitude=_selectedLocation.Longitude; } else _settings.LocationName=Location.Text.Trim(); _repository.Save(_settings,ApiKey.Password); Close();
    }
    private static string ValueOf(System.Windows.Controls.ComboBox box) => ((ComboBoxItem)box.SelectedItem).Content.ToString()!;
    private sealed record DisplayOption(string DeviceName,string Label) { public override string ToString()=>Label; }
}
