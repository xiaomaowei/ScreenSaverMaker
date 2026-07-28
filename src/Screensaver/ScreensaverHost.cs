using System.Text.Json;
using System.Windows;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Screensaver;
internal sealed class ScreensaverHost
{
    public void Run(string[] args)
    {
        var mode = args.FirstOrDefault()?.ToLowerInvariant() ?? "/s";
        // Windows Screen Saver Settings invokes configuration as /c:<parent HWND>.
        if (mode.StartsWith("/c", StringComparison.OrdinalIgnoreCase)) { new SettingsWindow(LoadManifest()).Show(); return; }
        var previewHandle = IntPtr.Zero;
        var isPreview = mode.StartsWith("/p", StringComparison.OrdinalIgnoreCase);
        var previewValue = mode.Length > 2 && mode[2] == ':' ? mode[3..] : args.Length > 1 ? args[1] : "";
        if (isPreview && (!long.TryParse(previewValue, out var raw) || (previewHandle = new IntPtr(raw)) == IntPtr.Zero)) return;
        var manifest = LoadManifest();
        var video = new EmbeddedMediaCacheService().GetVideoPath(manifest);
        if (string.IsNullOrWhiteSpace(video)) return;
        var windows = isPreview ? new[] { new ScreensaverWindow(video, manifest, true, previewHandle) } :
            System.Windows.Forms.Screen.AllScreens.Select(s => new ScreensaverWindow(video, manifest, false, IntPtr.Zero) { Left = s.Bounds.Left, Top = s.Bounds.Top, Width = s.Bounds.Width, Height = s.Bounds.Height }).ToArray();
        foreach (var window in windows) window.Show();
    }
    private static ScreensaverManifest LoadManifest()
    {
        using var stream = typeof(ScreensaverHost).Assembly.GetManifestResourceStream("screensaver-manifest.json");
        return stream is null ? new ScreensaverManifest(1, "development", "Video Screensaver", "Assets.Video.mp4", "") : JsonSerializer.Deserialize<ScreensaverManifest>(stream)!;
    }
}
