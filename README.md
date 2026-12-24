# Sherma Mirror

A small, transparent Windows desktop companion with a four-pose animation, optional singing and a horizontal mirror toggle. Built with C# and WPF.

## Build your own copy

1. Extract the entire ZIP. Keep the assets folder beside Sherma.cs and Build.cmd.
2. Double-click **Build.cmd**. You can open it in a text editor first to review the compiler command.
3. Open the **build** folder and double-click **ShermaMirror.exe**.

Requires 64-bit Windows with .NET Framework 4.x, WPF and the included framework C# compiler. The build runs offline. No Visual Studio, FFmpeg, video download or administrator access is needed. The script only compiles the app. It does not start it or install anything.

The generated executable contains the artwork and audio. Move it anywhere after building. Quit the widget before rebuilding in the same folder.

## Controls

| Gesture | Action |
| --- | --- |
| Drag | Move Sherma |
| Double-click | Start or mute the singing loop |
| Right-click > Mirror direction | Face left or right without interrupting playback |
| Right-click > Pause animation | Freeze or resume the animation independently of sound |
| Right-click > Size | Choose one of five sizes |
| Right-click > Always on top | Toggle pinning |
| Right-click > Reset position | Return to the bottom right |
| Right-click > Quit Sherma | Close the widget |

Sherma starts muted and facing right. Settings reset when you quit.

## How it works

Sherma.cs uses a transparent WPF window. The four 720 x 630 source crops in assets/ are in playback order. The code isolates Sherma using an outline mask specific to these poses. The included song.wav plays locally. No network connection or account is used.

Optional smoke test from PowerShell after building:

~~~powershell
(Start-Process .\build\ShermaMirror.exe -ArgumentList '--test' -Wait -PassThru).ExitCode
~~~

Zero indicates success. The test loads audio silently and checks animation, mirroring, pause, resume, resizing, pinning and closing.

## Credits and licensing

Unofficial fan project inspired by Team Cherry's Hollow Knight: Silksong. The four crops and audio come from the supplied [Sherma singing clip](https://www.youtube.com/shorts/dUTdEG57_x0).

The MIT license covers the code and build script only. The assets folder contains third-party material and is excluded from that license. This package grants no permission to redistribute the media. Check permissions before sharing this folder or any executable built from it.
