$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$assets=@('/resource:fix\dinput8.dll,loader','/resource:fix\scripts\DriverParallelLines.WidescreenFix.asi,fix','/resource:fix\scripts\DriverParallelLines.WidescreenFix.ini,wide','/resource:fix\scripts\dxwrapper.asi,wrapper','/resource:fix\scripts\dxwrapper.ini,dx','/resource:audio\dsound.dll,dsound','/resource:audio\dsoal-aldrv.dll,openal','/resource:audio\alsoft.ini,sound')
New-Item -ItemType Directory -Force public,fix\scripts,audio | Out-Null
$base=if(Test-Path '..\Driver PL Launcher.exe'){'..\Driver PL Launcher.exe'}else{'..\Launcher.exe'}
if(Test-Path $base){$asm=[Reflection.Assembly]::ReflectionOnlyLoadFrom((Resolve-Path $base).Path)}
foreach($entry in $assets){
 $path,$id=$entry.Substring(10).Split(',')
 if(Test-Path -LiteralPath $path){continue}
 $stream=$asm.GetManifestResourceStream($id)
 $target=[IO.File]::Create((Join-Path $PSScriptRoot $path))
 try{$stream.CopyTo($target)}finally{$target.Close();$stream.Close()}
}
if(!(Test-Path Controller.dll)){
if($asm -and ($asm.GetManifestResourceNames() -contains 'pad')){
$stream=$asm.GetManifestResourceStream('pad')
$target=[IO.File]::Create("$PSScriptRoot\Controller.dll")
try{$stream.CopyTo($target)}finally{$target.Close();$stream.Close()}
}else{
if($env:VSCMD_ARG_TGT_ARCH -ne 'x86'){throw 'Use x86 Visual Studio developer PowerShell to build Controller.cpp'}
& cl.exe /nologo /O2 /MT /EHsc /LD Controller.cpp
if($LASTEXITCODE){throw 'Controller build failed'}
}}
$assets+='/resource:Controller.dll,pad'
$csc="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /optimize+ /win32icon:icon.ico /platform:x86 "/out:public\Driver PL Launcher.exe" @assets /r:System.Web.Extensions.dll Native.cs Launcher.cs Artwork.cs
if($LASTEXITCODE){throw 'Build failed'}


