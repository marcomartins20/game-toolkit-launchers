$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$csc="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
& $csc /nologo Pack.cs
if($LASTEXITCODE){throw 'Pack compiler failed'}
.\Pack.exe
if($LASTEXITCODE){throw 'Pack failed'}
$resources=0..7 | ForEach-Object {"/resource:asset$_,asset$_"}
$icon=@()
if(Test-Path icon.ico){$icon+='/win32icon:icon.ico'}
& $csc /nologo /target:winexe /optimize+ /out:Launcher.exe @resources @icon Launcher.cs assets.cs
if($LASTEXITCODE){throw 'Build failed'}