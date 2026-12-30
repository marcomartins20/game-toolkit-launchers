$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$csc="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
& $csc /nologo Pack.cs
if($LASTEXITCODE){throw 'Pack compiler failed'}
.\Pack.exe
if($LASTEXITCODE){throw 'Pack failed'}
$resources=0..7 | ForEach-Object {"/resource:asset$_,asset$_"}
if($env:VSCMD_ARG_TGT_ARCH -ne 'x86'){throw 'Use an x86 Visual Studio developer shell.'}
& cl.exe /nologo /O2 /MT /EHsc /LD Controller.cpp
if($LASTEXITCODE){throw 'Controller build failed'}
$resources+=@('/resource:inputs\dxwrapper.dll,dx','/resource:Controller.dll,pad','/resource:inputs\dxwrapper.txt,license')
$icon=@()
if(Test-Path icon.ico){$icon+='/win32icon:icon.ico'}
& $csc /nologo /target:winexe /optimize+ "/out:Driver SF Launcher.exe" @resources @icon /r:System.Web.Extensions.dll Native.cs Launcher.cs assets.cs
if($LASTEXITCODE){throw 'Build failed'}