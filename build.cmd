@echo off
setlocal
cd /d "%~dp0"
if not exist bin mkdir bin
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:exe /optimize+ /out:bin\Pariah-Ultrawide.exe src\Ultrawide.cs src\Targets.cs
exit /b %errorlevel%
