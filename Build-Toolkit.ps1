$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$refs=Get-ChildItem 'C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\8.0.34\ref\net8.0\*.dll'|ForEach-Object {"/r:$($_.FullName)"}
$refs+=@('Microsoft.WinUI','WinRT.Runtime','Microsoft.Windows.SDK.NET','Microsoft.WindowsAppRuntime.Bootstrap.Net','Microsoft.InteractiveExperiences.Projection','Microsoft.Windows.ApplicationModel.Resources.Projection','Microsoft.Windows.AppLifecycle.Projection')|ForEach-Object {"/r:LauncherUI\$_.dll"}
dotnet 'C:\Program Files\dotnet\sdk\8.0.428\Roslyn\bincore\csc.dll' /nologo /nowarn:1701,1702 /target:winexe /platform:x64 /optimize+ /out:LauncherUI\Hub.dll @refs UI\Home.cs UI\Check.cs UI\Game.cs UI\Health.cs Start.cs
if($LASTEXITCODE){throw 'UI build failed'}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:LauncherUI\ToolkitUpdate.exe ToolkitUpdate.cs
if($LASTEXITCODE){throw 'Updater build failed'}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /win32icon:Toolkit.ico "/out:NFSMW Toolkit Launcher.exe" Host.cs

