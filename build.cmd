@echo off
setlocal
cd /d "%~dp0"
if not exist "deps\D3D8.dll" (echo Prepare deps with dependencies.ps1 or see TUNING.md & exit /b 1)
if not exist "deps\dgVoodoo.conf" exit /b 1
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /platform:x64 /resource:src\SDL3.dll,SDL3.dll /resource:SDL-LICENSE.txt,SDL-LICENSE.txt /target:winexe /optimize+ /out:"Pariah Launcher.exe" /resource:deps\D3D8.dll,D3D8.dll /resource:deps\dgVoodoo.conf,dgVoodoo.conf /resource:media\v6-defence.jpg,defence.jpg /resource:media\v6-combat.jpg,combat.jpg /resource:media\v6-launcher.jpg,launcher.jpg /resource:src\cover.jpg,cover.jpg /lib:"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF" /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Xaml.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll src\*.cs







