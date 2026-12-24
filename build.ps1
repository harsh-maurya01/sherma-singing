[CmdletBinding(DefaultParameterSetName='Sprites')]
param(
    [Parameter(ParameterSetName='Video', Mandatory=$true)][string]$Video,
    [Parameter(ParameterSetName='Video')][string]$FFmpeg = 'ffmpeg.exe',
    [Parameter(ParameterSetName='Sprites')][string]$Assets = "$PSScriptRoot/assets",
    [switch]$Test
)
$ErrorActionPreference = 'Stop'
$net = "$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319"
if (!(Test-Path "$net/csc.exe")) { throw 'Requires 64-bit Windows with .NET Framework 4.x and WPF.' }
$out = "$PSScriptRoot/build"
New-Item -ItemType Directory -Force -Path $out | Out-Null
$exe = "$out/ShermaMirror.exe"
$flags = @()
if ($PSCmdlet.ParameterSetName -eq 'Video') {
    $inputPath = (Resolve-Path -LiteralPath $Video).Path
    $Assets = Join-Path $out ([guid]::NewGuid().ToString())
    New-Item -ItemType Directory -Force -Path $Assets | Out-Null
    function Invoke-ClipTool {
        & $FFmpeg -nostdin -loglevel error -y -i $inputPath @args
        if ($LASTEXITCODE) { throw "FFmpeg failed with exit code $LASTEXITCODE" }
    }
    $probe = & $FFmpeg -nostdin -loglevel error -i $inputPath -frames:v 1 -an -f framehash - | Out-String
    if ($probe -notmatch '720x1280') { throw 'Expected the 720x1280 portrait clip. For other artwork use -Assets.' }
    $indices = 210,212,206,208
    for ($i=0; $i -lt 4; $i++) {
        $target = "$Assets/$i.png"
        Invoke-ClipTool -vf "select=eq(n\,$($indices[$i])),crop=720:630:0:290" '-frames:v' 1 $target
        if (!(Test-Path -LiteralPath $target)) { throw 'Missing video frame. Check the source clip length.' }
    }
    Invoke-ClipTool -vn -ac 1 -ar 44100 '-c:a' pcm_s16le "$Assets/song.wav"
} else {
    $flags += '/define:CUSTOM_SPRITES'
}
foreach ($name in '0.png','1.png','2.png','3.png','song.wav') {
    if (!(Test-Path -LiteralPath "$Assets/$name" -PathType Leaf)) { throw "Missing $Assets/$name. See README.md." }
}
& "$net/csc.exe" /nologo /target:winexe /optimize+ @flags "/out:$exe" `
    "/r:$net/WPF/PresentationFramework.dll" "/r:$net/WPF/PresentationCore.dll" `
    "/r:$net/WPF/WindowsBase.dll" /r:System.Xaml.dll `
    "/resource:$Assets/0.png,p0" "/resource:$Assets/1.png,p1" `
    "/resource:$Assets/2.png,p2" "/resource:$Assets/3.png,p3" `
    "/resource:$Assets/song.wav,audio" "$PSScriptRoot/Sherma.cs"
if ($LASTEXITCODE) { throw 'Compilation failed. Close any running copy of the output and retry.' }
if ($Test) {
    $process = Start-Process -FilePath $exe -ArgumentList '--test' -WindowStyle Hidden -Wait -PassThru
    if ($process.ExitCode) { throw "Widget test failed with code $($process.ExitCode)" }
    Write-Host 'Widget tests passed.'
}
Write-Host "Built $exe"



