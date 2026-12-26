$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$assets=@('/resource:fix\dinput8.dll,loader','/resource:fix\scripts\DriverParallelLines.WidescreenFix.asi,fix','/resource:fix\scripts\DriverParallelLines.WidescreenFix.ini,wide','/resource:fix\scripts\dxwrapper.asi,wrapper','/resource:fix\scripts\dxwrapper.ini,dx','/resource:audio\dsound.dll,dsound','/resource:audio\dsoal-aldrv.dll,openal','/resource:audio\alsoft.ini,sound')
New-Item -ItemType Directory -Force public,fix\scripts,audio | Out-Null
$asm=[Reflection.Assembly]::ReflectionOnlyLoadFrom((Resolve-Path '..\Launcher.exe').Path)
foreach($entry in $assets){
 $path,$id=$entry.Substring(10).Split(',')
 if(Test-Path -LiteralPath $path){continue}
 $stream=$asm.GetManifestResourceStream($id)
 $target=[IO.File]::Create((Join-Path $PSScriptRoot $path))
 try{$stream.CopyTo($target)}finally{$target.Close();$stream.Close()}
}
$csc="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /optimize+ /win32icon:icon.ico /out:public\Launcher.exe @assets Launcher.cs
if($LASTEXITCODE){throw 'Build failed'}

