using System.Windows;
namespace VideoScreensaverBuilder.Builder;
public partial class PreviewWindow : Window { public PreviewWindow(string path) { InitializeComponent(); Loaded+=(_,_)=>{Video.Source=new Uri(path);Video.Play();}; } private void Ended(object sender,RoutedEventArgs e){Video.Position=TimeSpan.Zero;Video.Play();} }
