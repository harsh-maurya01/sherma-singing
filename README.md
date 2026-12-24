# Sherma Mirror

A tiny Windows desktop companion built with C# and WPF. Drag the character around, flip its direction mid-animation, or double-click to play a looping sound. The app starts muted and runs offline.

## Build with your own artwork

Use 64-bit Windows with .NET Framework 4.x, WPF and PowerShell. The build uses the .NET Framework compiler directly.

1. Create an `assets` folder beside `build.ps1`.
2. Add four transparent PNGs named `0.png`, `1.png`, `2.png`, and `3.png`. Keep the canvas size and foot position consistent. An 8:7 canvas fits the window. Frames play in order about 12 times per second in total.
3. Add a PCM WAV file named `song.wav`. Use a clip that loops cleanly.
4. Open PowerShell in the repository folder and run the following commands.

~~~powershell
.\build.ps1 -Test
.\build\ShermaMirror.exe
~~~

Use `-Assets 'C:\path to\art'` to specify another folder. Close the running executable before rebuilding. The executable embeds the assets, so you can move it after compilation.

## Optional local video build

The original animation uses a specific 720 x 1280, 30 fps portrait clip of Sherma singing. If you have that clip and FFmpeg available locally, run the following command with your own file path.

~~~powershell
.\build.ps1 -Video 'C:\clips\sherma.mp4' -Test
~~~

If FFmpeg is outside PATH, add `-FFmpeg 'C:\tools\ffmpeg.exe'`. The script takes zero-based frames 210, 212, 206 and 208 in playback order, crops a 720 x 630 area beginning at (0, 290), and extracts the audio. The outline mask in `Sherma.cs` depends on this exact framing. Use the PNG build for other characters or different edits of the video.

## Controls

| Action | Result |
| --- | --- |
| Drag | Move the widget |
| Double-click | Play or mute the audio |
| Right-click > Mirror direction | Flip horizontally without restarting the loop |
| Right-click > Pause animation | Freeze the current pose independently of audio |
| Right-click > Size | Choose one of five sizes |
| Right-click > Always on top | Toggle window pinning |
| Right-click > Reset position | Return to the lower right of the primary desktop |
| Right-click > Quit Sherma | Exit |

Settings last for the current session. The `-Test` switch loads the sound without playing it and checks animation, mirroring, pausing, resizing, pinning and closing. For a manual check, drag the character while audio is enabled and flip it in both directions.

## Contributing

Keep code changes separate from local assets. Run the smoke test and describe any manual checks in your pull request. If you change the menu order, update the menu indexes in the smoke test.

## License and credits

The source code and build script use the [MIT License](LICENSE). This is an unofficial fan project inspired by Team Cherry's *Hollow Knight: Silksong*. Sherma, game artwork, video and audio are excluded from this repository and its license. Supply media you have permission to use. The build folder contains copies of the media, including inside the executable. Keep it private unless you have redistribution rights.
