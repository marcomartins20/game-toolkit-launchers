param([string]$ReleaseExe = "$PSScriptRoot\..\Driver SF Launcher.exe")
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$asm=[Reflection.Assembly]::ReflectionOnlyLoadFrom((Resolve-Path -LiteralPath $ReleaseExe).Path)
New-Item -ItemType Directory -Force public | Out-Null
$resources=@()
foreach($id in 'dx','license','pad'){
 $stream=$asm.GetManifestResourceStream($id)
 if(!$stream){throw "Missing runtime component $id"}
 $target=[IO.File]::Create("$PSScriptRoot\public\$id.bin")
 try{$stream.CopyTo($target)}finally{$target.Close();$stream.Close()}
 $resources+="/resource:public\$id.bin,$id"
}
$csc="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /optimize+ "/out:public\Driver SF Launcher.exe" @resources /r:System.Web.Extensions.dll Native.cs Launcher.cs KnownFiles.cs
if($LASTEXITCODE){throw 'Build failed'}