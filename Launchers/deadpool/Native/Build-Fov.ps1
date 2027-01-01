# Rebuild with LLVM-MinGW 20261215 and the upstream SafetyHook v0.9.1 amalgamation.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$SdkZip,[Parameter(Mandatory)][string]$CompilerBin)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
$cc=Join-Path $CompilerBin 'i686-w64-mingw32-clang.exe'
$cxx=Join-Path $CompilerBin 'i686-w64-mingw32-clang++.exe'
if((Get-FileHash -LiteralPath $SdkZip).Hash -ne 'BD636131BE3A95931DF0D256686AA792A2FF8D9C7ADC73773F27982EE2D8D334'){throw 'Expected safetyhook-amalgamated-zydis.zip v0.9.1'}
$work=Join-Path ([IO.Path]::GetTempPath()) ('DP-Fov-'+[guid]::NewGuid().ToString('N'))
[IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path -LiteralPath $SdkZip).Path,$work)
Push-Location (Join-Path $work 'amalgamated-dist')
try {
    & $cc -O2 -I. -c Zydis.c -o zydis.o
    if($LASTEXITCODE){throw 'Zydis compilation failed'}
    & $cxx -std=c++23 -O2 -c safetyhook.cpp -o hook.o
    if($LASTEXITCODE){throw 'SafetyHook compilation failed'}
    & $cxx -std=c++23 -O2 -shared -static -s '-Wl,--no-insert-timestamp' -I. "$PSScriptRoot/DeadpoolFov.cpp" hook.o zydis.o -o DeadpoolFov.dll
    if($LASTEXITCODE){throw 'Camera module compilation failed'}
    $expected=((Get-Content -LiteralPath "$root/Support.sha256"|Where-Object {$_ -like '*\DeadpoolFov.dll'}) -split '  ')[0]
    $digest=(Get-FileHash -LiteralPath DeadpoolFov.dll).Hash
    if($expected -ne $digest){throw "Different build $digest. Review the compiler and code before revising both hash pins. Output at $PWD"}
    Copy-Item -LiteralPath DeadpoolFov.dll -Destination "$root/Components/DeadpoolFov.dll" -Force
    "Verified $digest"
} finally {Pop-Location}
