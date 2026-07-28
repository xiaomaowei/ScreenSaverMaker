using System.Windows;
namespace VideoScreensaverBuilder.Screensaver;
public partial class App : System.Windows.Application
{
    private void OnStartup(object sender, StartupEventArgs e) => new ScreensaverHost().Run(e.Args);
}
