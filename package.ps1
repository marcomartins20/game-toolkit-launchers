$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$package="$pwd\BW2-Toolkit-Launcher-1.0-Beta5.zip"
$z=[IO.Compression.ZipFile]::Open($package,'Create')
try{
foreach($f in Get-ChildItem -LiteralPath LauncherUI -File -Recurse){
$name=$f.FullName.Substring($pwd.Path.Length+1).Replace('\','/')
if($name -eq 'LauncherUI/BW2 Toolkit Launcher.exe'){$name='BW2 Toolkit Launcher.exe'}
if($name -match '\.(log|tmp|original|pdb|sav|zip|7z)$'){throw $name}
[void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($z,$f.FullName,$name,'Optimal')
}
}finally{$z.Dispose()}
(Get-FileHash $package).Hash
(Get-Item $package).Length