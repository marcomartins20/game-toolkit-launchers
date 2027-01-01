$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
# Package the release inputs only. Never include a live settings file or user profiles.
$bundle=Join-Path $PSScriptRoot 'Components\DeadpoolSupport.zip'
$staging="$bundle.$([guid]::NewGuid().ToString('N')).tmp"
try {
    $archive=[IO.Compression.ZipFile]::Open($staging,'Create')
    try {
        foreach($row in Get-Content -LiteralPath 'Support.sha256'){
            $hash,$name=$row -split '  ',2
            $inputFile=Join-Path $PSScriptRoot $name
            if((Get-FileHash -LiteralPath $inputFile).Hash -ne $hash){throw "Unexpected file: $name. Restore from the full ZIP."}
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$inputFile,$name.Replace('\','/'))
        }
    } finally {$archive.Dispose()}
    [IO.File]::Move($staging,$bundle,$true)
} finally {if(Test-Path -LiteralPath $staging){Remove-Item -LiteralPath $staging}}
$refs=Get-ChildItem 'C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\8.0.34\ref\net8.0\*.dll'|ForEach-Object {"/r:$($_.FullName)"}
$refs+=@('Microsoft.WinUI','WinRT.Runtime','Microsoft.Windows.SDK.NET','Microsoft.WindowsAppRuntime.Bootstrap.Net','Microsoft.InteractiveExperiences.Projection','Microsoft.Windows.ApplicationModel.Resources.Projection','Microsoft.Windows.AppLifecycle.Projection')|ForEach-Object {"/r:LauncherUI\$_.dll"}
dotnet 'C:\Program Files\dotnet\sdk\8.0.428\Roslyn\bincore\csc.dll' /nologo /nowarn:1701,1702 /target:winexe /platform:x64 /optimize+ /resource:Toolkit.ico,ToolkitIcon /resource:AppMark.png,AppMark /resource:Components\DeadpoolSupport.zip,DeadpoolSupport /out:LauncherUI\Hub.dll @refs UI\Home.cs UI\Check.cs UI\Game.cs UI\Support.cs UI\Camera.cs Start.cs
if($LASTEXITCODE){throw 'UI build failed'}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /win32icon:Toolkit.ico /main:ToolkitUpdate /out:LauncherUI\ToolkitUpdate.exe ToolkitUpdate.cs Host.cs
if($LASTEXITCODE){throw 'Updater build failed'}
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /win32icon:Toolkit.ico "/out:Deadpool Toolkit Launcher.exe" Host.cs
if($LASTEXITCODE){throw 'Host build failed'}
