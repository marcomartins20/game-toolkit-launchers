@echo off
setlocal
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /win32icon:src\Riddick.ico /target:winexe /optimize+ /platform:x64 /codepage:65001 /resource:src\SDL3.dll,SDL3.dll /resource:SDL-LICENSE.txt,SDL-LICENSE.txt /out:"Riddick Launcher.exe" /lib:"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF" /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Xaml.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll src\*.cs






