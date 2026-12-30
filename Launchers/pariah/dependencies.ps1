$ErrorActionPreference='Stop'
$zip=Join-Path $PSScriptRoot 'dgVoodoo2_87_8.zip'
if(!(Test-Path -LiteralPath $zip)){
    Invoke-WebRequest -UseBasicParsing 'https://github.com/dege-diosg/dgVoodoo2/releases/download/v2.87.8/dgVoodoo2_87_8.zip' -OutFile $zip
}
if((Get-FileHash -LiteralPath $zip).Hash -ne '8f711a0cadd8d9b74a5092c2cc2805a07c5ace9940d5acd5e2eaf8007c979b9f'){throw 'Invalid dgVoodoo archive'}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive=[IO.Compression.ZipFile]::OpenRead($zip)
try{
    $out=[IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot 'deps'))
    foreach($name in 'MS/x86/D3D8.dll','dgVoodoo.conf'){
        [IO.Compression.ZipFileExtensions]::ExtractToFile($archive.GetEntry($name),(Join-Path $out.FullName ([IO.Path]::GetFileName($name))),$true)
    }
}finally{$archive.Dispose()}
