using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media;
namespace VideoScreensaverBuilder.Builder;
internal sealed class MediaValidationService
{
    public async Task<(bool IsValid,string Message)> ValidateAsync(string path)
    {
        if(!File.Exists(path)||!string.Equals(Path.GetExtension(path),".mp4",StringComparison.OrdinalIgnoreCase))return (false,"Choose an MP4 file.");
        try { var player=new MediaPlayer(); var done=new TaskCompletionSource<bool>(); player.MediaOpened+=(_,_)=>done.TrySetResult(true); player.MediaFailed+=(_,e)=>done.TrySetException(e.ErrorException); player.Open(new Uri(path)); await done.Task.WaitAsync(TimeSpan.FromSeconds(10)); var duration=player.NaturalDuration.HasTimeSpan?player.NaturalDuration.TimeSpan.ToString(@"mm\:ss"):"unknown duration"; player.Close(); return (true,$"Windows media playback verified · {duration}"); }
        catch { return (false,"Windows could not play this MP4. Convert it to MP4 with H.264/AVC video and AAC audio."); }
    }
}
