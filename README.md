# OpenCut :D

![OpenCut editor preview](photos/Opencutthumbnail.png)

OpenCut is a free, open-source video editor for the web. We have also been
working on a Windows desktop shell, so the editor can live in its own app window
instead of another browser tab.

## What’s new :O

- **A more useful preview:** playback is smoother, and you can zoom into the
  canvas and pan around it when you need to work on fine details. Fit-to-view
  and actual-size controls make it easy to get back to the full frame.
- **More room to create:** set a custom canvas size, choose a solid, gradient,
  or blurred background, and use masks on video and image layers.
- **More control on the timeline:** edit keyframe easing in the graph editor,
  adjust clip speed and volume, and work with multiple clips together.
- **A clearer editing workspace:** updated timeline spacing and audio waveforms
  make it easier to follow tracks and see what is happening during playback.

## Windows desktop app :P

The Windows app wraps the hosted editor in a desktop window built with
WebView2. It has a custom dark title bar, back/forward/reload controls, and an
address bar. The .NET runtime is bundled with the app, but an internet
connection and the Microsoft Edge WebView2 Runtime are still required.

To build the Windows app from the repository root, run this in PowerShell:

```powershell
.\apps\windows\build.ps1
```

The script publishes a self-contained x64 `OpenCut.exe` and adds shortcuts to
the current user's Desktop and Start Menu.

## Run the web app locally

Install [Bun](https://bun.sh/docs/installation), then from the repository root:

```bash
bun install
bun dev:web
```

The editor will be available at [http://localhost:3000](http://localhost:3000).
Docker is optional; it is useful when you want to run the local database and
other supporting services.

## Project layout

- `apps/web/` — the Next.js editor
- `apps/windows/` — the Windows WebView2 desktop shell
- `apps/desktop/` — an early native GPUI app
- `rust/` — shared rendering, effects, masks, and time code

OpenCut is licensed under the [MIT License](LICENSE).
