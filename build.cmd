@echo off
setlocal
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /platform:x64 /resource:src\SDL3.dll,SDL3.dll /resource:SDL-LICENSE.txt,SDL-LICENSE.txt /target:winexe /optimize+ /out:Pariah-Launcher.exe /resource:src\cover.jpg,cover.jpg /lib:"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF" /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Xaml.dll src\*.cs
