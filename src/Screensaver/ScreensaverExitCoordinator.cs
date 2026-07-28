namespace VideoScreensaverBuilder.Screensaver;
internal static class ScreensaverExitCoordinator
{
    private static readonly object Gate=new(); private static readonly HashSet<ScreensaverWindow> Windows=[];
    public static void Register(ScreensaverWindow window) { lock(Gate) Windows.Add(window); }
    public static void Unregister(ScreensaverWindow window) { lock(Gate) Windows.Remove(window); }
    public static void ExitAll()
    {
        ScreensaverWindow[] windows; lock(Gate) windows=Windows.ToArray();
        foreach(var window in windows) window.Dispatcher.BeginInvoke(window.Close);
    }
}
