using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Screensaver;
internal sealed class EmbeddedMediaCacheService
{
    public string? GetVideoPath(ScreensaverManifest manifest)
    {
        try {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VideoScreensaverBuilder", "Cache", manifest.ScreenSaverId);
            var path = Path.Combine(folder, "video.mp4"); Directory.CreateDirectory(folder);
            if (File.Exists(path) && Hash(path) == manifest.VideoSha256) return path;
            using var source = Assembly.GetExecutingAssembly().GetManifestResourceStream(manifest.VideoResourceName);
            if (source is null) return null; using var target = File.Create(path); source.CopyTo(target); return path;
        } catch (Exception ex) { Log.Write(manifest.ScreenSaverId, ex.ToString()); return null; }
    }
    private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
}
internal static class Log { public static void Write(string id, string text) { var p=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"VideoScreensaverBuilder","Logs",id); Directory.CreateDirectory(p); File.AppendAllText(Path.Combine(p,"screensaver.log"), $"{DateTimeOffset.Now:u} {text}{Environment.NewLine}"); } }
