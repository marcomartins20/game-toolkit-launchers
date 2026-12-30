$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$stream=[IO.MemoryStream]::new()
$archive=[IO.Compression.ZipArchive]::new($stream,[IO.Compression.ZipArchiveMode]::Create,$true)
foreach($row in Get-Content mods.txt){
 $hash,$prior,$game,$rel=$row -split '\|'
 if((Split-Path $game -Leaf) -notin 'dxwrapper.dll','dxwrapper.ini','version.dll'){continue}
 $source="$pwd\Fix2\$rel"
 if((Get-FileHash -LiteralPath $source).Hash -ne $hash){throw "Wrong build of $rel"}
 [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$source,$rel.Replace('\','/'))
}
$archive.Dispose()
[IO.File]::WriteAllBytes("$pwd\dx-public.zip",$stream.ToArray())
$stream.Dispose()
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe '/out:LauncherUI\BW2 Toolkit Launcher.exe' Boot.cs
if($LASTEXITCODE){throw 'Bootstrap build failed'}
$env:DOTNET_CLI_HOME="$pwd\work"
$env:DOTNET_NOLOGO='1'
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$r=Get-ChildItem 'C:\Program Files\dotnet\packs\Microsoft.NETCore.App.Ref\8.0.34\ref\net8.0\*.dll'|ForEach-Object {"/r:$($_.FullName)"}
$r+=@('Microsoft.WinUI','WinRT.Runtime','Microsoft.Windows.SDK.NET','Microsoft.WindowsAppRuntime.Bootstrap.Net','Microsoft.InteractiveExperiences.Projection','Microsoft.Windows.ApplicationModel.Resources.Projection','Microsoft.Windows.AppLifecycle.Projection')|ForEach-Object {"/r:LauncherUI\$_.dll"}
dotnet 'C:\Program Files\dotnet\sdk\8.0.428\Roslyn\bincore\csc.dll' /nologo /nowarn:1701 /resource:dx-public.zip,mods /resource:mods.txt,index /target:winexe /platform:x64 /optimize+ /out:LauncherUI\Hub.dll @r Hub.cs Engine.cs Updates.cs



if($LASTEXITCODE){throw 'UI build failed'}