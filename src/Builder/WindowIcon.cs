using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace VideoScreensaverBuilder.Builder;
internal static class WindowIcon
{
    public static ImageSource Application() => new BitmapImage(new Uri("pack://application:,,,/Assets/AppIcon.png"));
}
