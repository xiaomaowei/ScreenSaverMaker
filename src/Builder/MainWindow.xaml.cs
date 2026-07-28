using System;
using System.IO;
using Microsoft.Win32;
using System.Diagnostics;
using System.Windows;
namespace VideoScreensaverBuilder.Builder;
public partial class MainWindow : Window
{
    private readonly MediaValidationService _validator=new();
    public MainWindow() { InitializeComponent(); Icon=WindowIcon.Application(); ShowInTaskbar=true; }
    private async void BrowseVideo_Click(object sender,RoutedEventArgs e) { var d=new OpenFileDialog { Filter="MP4 video|*.mp4" }; if(d.ShowDialog()!=true)return; VideoPath.Text=d.FileName; var r=await _validator.ValidateAsync(d.FileName); Status.Text=r.Message; if(r.IsValid && string.IsNullOrWhiteSpace(OutputPath.Text))OutputPath.Text=Path.ChangeExtension(d.FileName,".scr"); }
    private void BrowseOutput_Click(object sender,RoutedEventArgs e) { var d=new SaveFileDialog { Filter="Screensaver|*.scr",FileName=string.IsNullOrWhiteSpace(NameBox.Text)?"Screensaver.scr":$"{NameBox.Text}.scr"}; if(d.ShowDialog()==true)OutputPath.Text=d.FileName; }
    private void Preview_Click(object sender,RoutedEventArgs e) { if(File.Exists(VideoPath.Text))new PreviewWindow(VideoPath.Text).Show(); else Status.Text="Choose a video first."; }
    private async void Build_Click(object sender,RoutedEventArgs e) { if(string.IsNullOrWhiteSpace(VideoPath.Text)||string.IsNullOrWhiteSpace(OutputPath.Text)||string.IsNullOrWhiteSpace(NameBox.Text)){Status.Text="Choose a video, name, and output file.";return;} var v=await _validator.ValidateAsync(VideoPath.Text); if(!v.IsValid){Status.Text=v.Message;return;} IsEnabled=false; BuildProgress.Visibility=Visibility.Visible; try { var progress=new Progress<string>(message=>Status.Text=message); await new BuildService().BuildAsync(VideoPath.Text,NameBox.Text,OutputPath.Text,progress); Status.Text=$"Built: {OutputPath.Text}"; } catch(Exception ex) { Status.Text=$"Build failed: {ex.Message}"; } finally { BuildProgress.Visibility=Visibility.Collapsed; IsEnabled=true; } }
}
