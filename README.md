# Driver Parallel Lines Launcher 1.0

Portable Windows launcher for the PC edition of Driver: Parallel Lines. Configure graphics, camera, turn signals and audio, then launch with portable profiles and automatic backups.

**Tested in-game.** Version 1.0 has been confirmed to work during gameplay on Windows.

## Quick start

1. Download **DPL-Launcher-1.0-EN.zip** from [Releases](https://github.com/marcomartins20/driver-parallel-lines-launcher/releases/tag/v1.0).
2. Extract the archive beside **DriverParallelLines.exe** in a writable local folder. Back up existing mods first.
3. Run **Launcher.exe**. It extracts missing components on startup. Existing DLL, ASI and INI files take priority, so older versions may lack some options. Use a clean game installation for the bundled defaults.
4. Choose **Save** to apply settings or **Play** to save and launch. **Reload** discards unsaved edits.

## Launcher screenshots

Select a screenshot to view it at full size.

| Display and frame rate | Widescreen Fix and graphics |
| --- | --- |
| [![Window mode, FPS limit and VSync](docs/images/display.png)](docs/images/display.png) | [![Field of view, anti-aliasing and filtering](docs/images/graphics.png)](docs/images/graphics.png) |
| **Resolution filters** | **Camera and turn signals** |
| [![Minimum and maximum resolution filters](docs/images/resolutions.png)](docs/images/resolutions.png) | [![Free look, camera return and turn signal controls](docs/images/driving.png)](docs/images/driving.png) |

## Required separately

- A working Windows PC installation of Driver: Parallel Lines, including its original files and libraries. The game is not included.
- Windows with [Microsoft .NET Framework 4.8 or later](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48) for Windows Forms and System.Drawing.
- [DirectX End-User Runtimes, June 2010](https://www.microsoft.com/en-us/download/details.aspx?id=8109) for legacy DirectX 9 and XInput components, including D3DX9_30 and D3DX9_43. Windows provides Direct3D 9 and the graphics driver must support the game.
- [Microsoft Visual C++ v14 Redistributable, x86](https://aka.ms/vs/17/release/vc_redist.x86.exe) for the 32-bit plugins, including VCRUNTIME140, MSVCP140 and MSVCP140_ATOMIC_WAIT. Use x86 even on 64-bit Windows.
- Write access to the game folder and Documents, a local drive, NTFS junction support and the Windows command processor for mklink /J. No separate batch file is required.

The launcher does not install system runtimes or download files at startup.

## Bundled dependencies

| Component | Build | Purpose |
| --- | --- | --- |
| [Widescreen Fix](https://github.com/ThirteenAG/WidescreenFixesPack/tree/dcc15ba) | September 29, 2026 · dcc15ba | Aspect ratio, HUD, radar, camera, SMAA and turn signals |
| [Ultimate ASI Loader](https://github.com/ThirteenAG/Ultimate-ASI-Loader/tree/6b44066) | 9.7.4 · 6b44066 | Loads ASI plugins through dinput8.dll |
| [DxWrapper](https://github.com/elishacloud/dxwrapper) | 1.8.8600.25 | Direct3D 9, window modes, filters and FPS control |
| [DSOAL](https://github.com/kcat/dsoal) | dsound.dll file version 5.3.1.904 | DirectSound to OpenAL translation |
| [OpenAL Soft](https://github.com/kcat/openal-soft/tree/1.25.0) | 1.25.0 | Audio rendering, EAX and HRTF |

The [official Widescreen Fix archive](https://github.com/ThirteenAG/WidescreenFixesPack/releases/tag/driverpl) supplies the first three components. Its SHA-256 is `9d3fd135d9de6a3538de0a43f24f6bb505722bb75a9191c6bfed0a4cbab176be`. Third-party notices are in the licenses folder.

## Playing and saving

The included settings start in windowed mode at 60 FPS. Select the actual resolution in the game. The Resolutions tab filters its list of up to 100 modes. Disable MSAA in the launcher and game when using SMAA. Free look replaces the side and rear view controls. Click a signal key field and press a key to rebind it.

Always start through Launcher.exe. **Save** holds profiles and Config.DPLUser. An existing ! Portable Save folder is renamed to Save if Save does not exist. During play, the launcher temporarily redirects Documents/My Games/Driver Parallel Lines to Save with a junction. It moves any ordinary local profile folder aside and restores it after the game exits. A different existing junction blocks launch.

Keep the drive connected. After an interruption, reopen the launcher from the same path to recover. Backups accumulate in **Backups**. Restoring replaces the whole Save folder after creating a safety copy. Mod settings are left unchanged. Never share Save or Backups.

## Building and verification

Use Windows PowerShell 5.1 and the .NET Framework C# compiler. Run Source/build.ps1 from the extracted release. It reads embedded resources from the adjacent release Launcher.exe and builds Source/public/Launcher.exe. If starting from the GitHub source archive, place the release Launcher.exe in the repository root first. No game files are required to compile.

Separate tests with a simulated game process and an isolated Documents folder covered junction cleanup, settings, plugin toggling, backup and restore.

This is an independent community project.
