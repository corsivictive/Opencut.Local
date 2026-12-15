# OpenCut for Windows

This Windows desktop shell opens the hosted OpenCut editor in Microsoft Edge
WebView2. Projects created in the editor are stored in the app's local WebView2
profile under `%LOCALAPPDATA%\OpenCut\WebView2`. It includes a custom dark title
bar with browser navigation, window controls, and a shared OpenCut icon across
the app window, taskbar, and Start Menu shortcut.
The editor prefers low-power graphics adapters and can request a software
adapter when the browser provides one; software rendering may reduce playback
performance.

The app requires an internet connection and the Microsoft Edge WebView2 Runtime.
The runtime is commonly installed with Microsoft Edge; if it is missing, install
the [Evergreen WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/).

## Build and add app shortcuts

From the repository root, run this in PowerShell:

```powershell
.\apps\windows\build.ps1
```

The script publishes a self-contained x64 executable to
`apps\windows\publish\OpenCut.exe` and refreshes the `OpenCut` shortcuts on the
Windows Desktop and in the per-user Start Menu. Both shortcuts use the app icon
from `apps\windows\OpenCut.ico`. The .NET runtime is bundled; WebView2 is
provided by Microsoft's installed runtime.
