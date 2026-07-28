using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Screensaver;
public partial class ScreensaverWindow : Window
{
    private readonly bool _preview; private readonly IntPtr _parent; private System.Windows.Point _start; private readonly DateTime _opened = DateTime.UtcNow; private readonly ScreensaverSettings _settings;
    public ScreensaverWindow(string videoPath, ScreensaverManifest manifest, bool preview, IntPtr parent)
    { InitializeComponent(); _preview=preview; _parent=parent; _settings=new SettingsRepository(manifest.ScreenSaverId).Load(); Video.Source=new Uri(videoPath); if(preview) { Topmost=false; ShowInTaskbar=false; SourceInitialized+=(_,_)=>AttachPreviewHost(); } Loaded += async (_,_)=> { if(!_preview) ScreensaverExitCoordinator.Register(this); Video.Play(); _start=Mouse.GetPosition(this); var t=new DispatcherTimer { Interval=TimeSpan.FromSeconds(1)}; t.Tick+=(_,_)=>UpdateOverlay(); t.Start(); UpdateOverlay(); if (!preview) Cursor=System.Windows.Input.Cursors.None; await UpdateWeatherAsync(manifest.ScreenSaverId); }; Closed+=(_,_)=>ScreensaverExitCoordinator.Unregister(this); }
    private void AttachPreviewHost() { var h=new System.Windows.Interop.WindowInteropHelper(this).Handle; SetParent(h,_parent); GetClientRect(_parent,out var r); Left=0;Top=0;Width=Math.Max(1,r.Right-r.Left);Height=Math.Max(1,r.Bottom-r.Top); }
    private async Task UpdateWeatherAsync(string id) { if(!_settings.ShowWeather)return; try { var result=await new WeatherCacheService(id).GetAsync(_settings,new SettingsRepository(id).GetApiKey(),CancellationToken.None); if(result is not null) Weather.Text=$"{_settings.LocationName} · {result.Temperature:0}°{(_settings.WeatherUnits==WeatherUnits.Metric?"C":"F")} · {result.Description}\nFeels like {result.FeelsLike:0}°"; } catch { } }
    private void VideoEnded(object sender, RoutedEventArgs e) { Video.Position=TimeSpan.Zero; Video.Play(); }
    private void UpdateOverlay() { Overlay.Visibility=(_settings.ShowClock||_settings.ShowDate||_settings.ShowWeather) ? Visibility.Visible : Visibility.Collapsed; Overlay.HorizontalAlignment=_settings.OverlayPosition.Contains("Left")?System.Windows.HorizontalAlignment.Left:System.Windows.HorizontalAlignment.Right; Overlay.VerticalAlignment=_settings.OverlayPosition.StartsWith("Top")?System.Windows.VerticalAlignment.Top:System.Windows.VerticalAlignment.Bottom; var font=new System.Windows.Media.FontFamily(_settings.OverlayFontFamily); Clock.FontFamily=font; Date.FontFamily=font; Clock.FontSize=_settings.OverlayFontSize; Date.FontSize=Math.Max(12,_settings.OverlayFontSize*0.5); Clock.Opacity=_settings.OverlayTextOpacity; Date.Opacity=_settings.OverlayTextOpacity; var n=DateTime.Now; Clock.Text=_settings.ShowClock?n.ToString(_settings.Use24HourTime?"HH:mm":"h:mm tt"):""; Date.Text=_settings.ShowDate?n.ToString("yyyy-MM-dd"):""; }
    protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e) { if(!_preview) ScreensaverExitCoordinator.ExitAll(); base.OnKeyDown(e); }
    protected override void OnMouseDown(MouseButtonEventArgs e) { if(!_preview) ScreensaverExitCoordinator.ExitAll(); base.OnMouseDown(e); }
    protected override void OnMouseMove(System.Windows.Input.MouseEventArgs e) { if(!_preview && DateTime.UtcNow-_opened>TimeSpan.FromSeconds(1) && (e.GetPosition(this)-_start).Length>=10) ScreensaverExitCoordinator.ExitAll(); base.OnMouseMove(e); }
    [DllImport("user32.dll")] private static extern IntPtr SetParent(IntPtr child,IntPtr parent); [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hWnd,out RECT rect); private struct RECT { public int Left,Top,Right,Bottom; }
}
