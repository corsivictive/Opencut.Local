# OpenCut for Windows

![OpenCut thumbnail](![OpenCut thumbnail](photos/Opencutthumbnail.png)

OpenCut is a free, open-source video editor. This Windows app opens the hosted
OpenCut editor in a desktop window using Microsoft Edge WebView2. It includes a
custom title bar, browser navigation controls, and an address bar.

## Install

Run [OpenCut-Setup.exe](OpenCut-App/OpenCut-Setup.exe) from the `OpenCut-App`
folder. The installer installs OpenCut for the current Windows user and adds
shortcuts to the Desktop and Start Menu. To remove it, use Windows
**Settings > Apps > Installed apps**.

To launch without installing, run
[OpenCut.exe](OpenCut-App/OpenCut.exe) from the same folder.

## Requirements

- Windows x64
- An internet connection
- The Microsoft Edge WebView2 Runtime, which is included with Microsoft Edge
  on most systems. If it is missing, install the
  [Evergreen WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).

The .NET runtime is bundled with the app.

## Projects and browser data

OpenCut opens the hosted editor at [opencut.app/projects](https://opencut.app/projects).
Its WebView2 browser profile is stored locally at
`%LOCALAPPDATA%\OpenCut\WebView2`.
