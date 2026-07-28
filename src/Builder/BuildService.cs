using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text.Json;
using VideoScreensaverBuilder.Shared;
namespace VideoScreensaverBuilder.Builder;
internal sealed class BuildService
{
    public async Task BuildAsync(string video,string name,string output,IProgress<string>? progress = null)
    {
        progress?.Report("Preparing screensaver files…"); var root=FindRoot(); var screensaver=Path.Combine(root,"src","Screensaver","Screensaver.csproj"); if(!File.Exists(screensaver))throw new InvalidOperationException("Screensaver template project was not found.");
        var work=Path.Combine(Path.GetTempPath(),"VideoScreensaverBuilder",Guid.NewGuid().ToString("N")); Directory.CreateDirectory(work); var manifest=Path.Combine(work,"screensaver-manifest.json");
        var sha=Convert.ToHexString(SHA256.HashData(await File.ReadAllBytesAsync(video))).ToLowerInvariant(); var data=new ScreensaverManifest(1,Guid.NewGuid().ToString(),name,"Assets.Video.mp4",sha); await File.WriteAllTextAsync(manifest,JsonSerializer.Serialize(data));
        progress?.Report("Publishing self-contained x64 screensaver…"); var publish=Path.Combine(work,"publish"); var args=$"publish \"{screensaver}\" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:VideoPath=\"{video}\" -p:ManifestPath=\"{manifest}\" -o \"{publish}\"";
        var p=Process.Start(new ProcessStartInfo("dotnet",args){UseShellExecute=false,RedirectStandardError=true,RedirectStandardOutput=true,CreateNoWindow=true}) ?? throw new InvalidOperationException("Could not start dotnet publish."); var stdout=p.StandardOutput.ReadToEndAsync(); var stderr=p.StandardError.ReadToEndAsync(); await Task.WhenAll(stdout,stderr,p.WaitForExitAsync()); var outputText=stdout.Result+stderr.Result; if(p.ExitCode!=0)throw new InvalidOperationException(outputText);
        progress?.Report("Copying generated .scr file…"); Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!); File.Copy(Path.Combine(publish,"Screensaver.exe"),output,true);
    }
    private static string FindRoot() { for(var d=new DirectoryInfo(AppContext.BaseDirectory);d is not null;d=d.Parent)if(File.Exists(Path.Combine(d.FullName,"VideoScreensaverBuilder.sln")))return d.FullName; throw new InvalidOperationException("Run the Builder from the source distribution so its template project is available."); }
}
