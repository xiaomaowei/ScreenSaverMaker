# Video Screensaver Builder

Version 0.1.2

Windows WPF builder for creating a self-contained `.scr` from one MP4 video. The generated screensaver supports `/s`, `/c`, and `/p <HWND>`, loops muted video, stores per-user settings in HKCU, and protects an OpenWeather key with DPAPI.

## Prerequisites

Install the .NET 8 SDK on the builder machine. Use an MP4 that Windows can play (H.264/AVC video with AAC or no audio is the supported target).

## Build and run

```powershell
dotnet build VideoScreensaverBuilder.sln
dotnet run --project src/Builder/Builder.csproj
```

Select an MP4, validate it, choose an output path, then select **Build SCR**. The builder invokes `dotnet publish` for `win-x64`, self-contained single-file output and writes the executable as your chosen `.scr` file. Builder machines must retain this source template layout; generated `.scr` files run independently.

During packaging, an animated progress bar and stage message show preparation, publishing, and final file-copy progress. In Windows Screen Saver Settings, **Settings** opens the generated screensaver's `/c` configuration window.

## Display behavior

The screensaver fills each selected screen at its native resolution, preserving the video's aspect ratio and trimming only the excess edges. In **Settings** (`/c`), choose **All screens** or one currently connected display. The screen list includes its Windows device name and resolution. When one display is selected, the other connected displays show pure black. The selection is saved per generated screensaver and automatically falls back to all screens if that display is disconnected.

## Validation boundary

This checkout is statically buildable. Validate actual `/p` Control Panel hosting, multi-monitor playback, and first-start extraction on the intended Windows deployment environment with a representative H.264/AAC MP4.

## License

MIT. See [LICENSE](LICENSE).
