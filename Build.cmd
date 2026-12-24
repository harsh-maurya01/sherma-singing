@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%NET%\csc.exe" (
  echo Requires 64-bit Windows with .NET Framework 4.x and WPF.
  goto failed
)
if not exist build mkdir build
"%NET%\csc.exe" /nologo /target:winexe /optimize+ /out:build\ShermaMirror.exe ^
  /reference:"%NET%\WPF\PresentationFramework.dll" ^
  /reference:"%NET%\WPF\PresentationCore.dll" ^
  /reference:"%NET%\WPF\WindowsBase.dll" /reference:System.Xaml.dll ^
  /resource:assets\0.png,p0 /resource:assets\1.png,p1 ^
  /resource:assets\2.png,p2 /resource:assets\3.png,p3 ^
  /resource:assets\song.wav,audio Sherma.cs
if errorlevel 1 goto failed
echo Built build\ShermaMirror.exe. Open it to start the widget.
popd
exit /b 0

:failed
echo Build failed. Check the extracted files and close any running copy in the build folder.
popd
pause
exit /b 1
