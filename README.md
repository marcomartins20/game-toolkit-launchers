﻿# Driver Parallel Lines Launcher 1.2

**By SkyforgerPT** · Windows · English

Play Driver: Parallel Lines with **local portable saves**, ultrawide support, a 5K2K resolution filter and a configurable FPS limit. Adjust your display, camera, turn signals, controller and audio before starting the game.

[Download the latest release](https://github.com/marcomartins20/driver-parallel-lines-launcher/releases/latest) · [All releases](https://github.com/marcomartins20/driver-parallel-lines-launcher/releases)

[View all 11 launcher tabs](#screenshots)

## Windows 11 interface

**WinUI 3 · 1.2 · SkyforgerPT**  
[Download DPL-Launcher-1.2-EN.zip](https://github.com/marcomartins20/driver-parallel-lines-launcher/releases/download/v1.2/DPL-Launcher-1.2-EN.zip) · [Release notes](https://github.com/marcomartins20/driver-parallel-lines-launcher/releases/tag/v1.2)

Extract the **entire ZIP** into the game directory. Keep **Driver PL Launcher.exe** and **LauncherUI** together. The x64 UI includes its .NET and Windows App SDK runtimes. The game settings engine uses .NET Framework 4.8. If the UI folder is missing, the previous settings window opens for recovery.

Open **Dependencies** before the first launch. **Refresh** checks again. For a missing Microsoft runtime, use **Download**, then **Install…** and select the signed setup file. Complete the publisher's prompts. File detection checks presence and does not guarantee a working driver.

The launcher restores missing bundled components on startup. Use **Components** for Widescreen Fix, DxWrapper and DSOAL. For borderless mode, keep DxWrapper enabled and choose **Display → Borderless fullscreen**. Use **Dependencies** to check Microsoft x86 runtimes.

The resolution menu includes modes reported by the primary display alongside common ultrawide and 5K2K presets. Native XInput is preferred. When XInput is absent, a detected legacy joystick can use the optional arrow key, Enter and Escape mapping while the game has focus. Disable competing input mappers. The interface follows the Windows animation setting. Mica depends on Windows transparency settings.

**Local saves** live under `Saves` beside the launcher. With the game closed, a legacy save directory is renamed on first start. If both directories contain data, back them up and reconcile them before launching. Finish any interrupted game session with your previous launcher before upgrading.

## Quick start

1. Download **DPL-Launcher-1.2-EN.zip** from Releases. Back up your game and existing mods before upgrading.
2. Place **Driver PL Launcher.exe** next to **DriverParallelLines.exe** in a writable local folder. Keep the included licenses. If upgrading from 1.0, use the new filename in your shortcuts.
3. Open **Driver PL Launcher.exe**. It extracts missing components and keeps existing settings. It reads the artwork from supported copies of the game's own opening videos. Other builds use a text or icon fallback.
4. Choose **Save** to apply changes or **Play** to save and launch. Reopen the launcher to discard pending edits. Always start through the launcher to use portable saves.

## Screenshots

Select a screenshot to open it at full size. Controller and wheel tabs are shown without connected hardware.

| Display | Graphics |
| --- | --- |
| [![Driver PL Launcher — Display](docs/images/display.png)](docs/images/display.png) | [![Driver PL Launcher — Graphics](docs/images/graphics.png)](docs/images/graphics.png) |

| Resolutions | Driving |
| --- | --- |
| [![Driver PL Launcher — Resolutions](docs/images/resolutions.png)](docs/images/resolutions.png) | [![Driver PL Launcher — Driving](docs/images/driving.png)](docs/images/driving.png) |

| Controller | Wheel |
| --- | --- |
| [![Driver PL Launcher — Controller](docs/images/controller.png)](docs/images/controller.png) | [![Driver PL Launcher — Wheel](docs/images/wheel.png)](docs/images/wheel.png) |

| Audio | Advanced |
| --- | --- |
| [![Driver PL Launcher — Audio](docs/images/audio.png)](docs/images/audio.png) | [![Driver PL Launcher — Advanced](docs/images/advanced.png)](docs/images/advanced.png) |

| Components | Saves |
| --- | --- |
| [![Driver PL Launcher — Components](docs/images/mods.png)](docs/images/mods.png) | [![Driver PL Launcher — Saves](docs/images/saves.png)](docs/images/saves.png) |

**Dependencies**

[![Driver PL Launcher — Dependencies](docs/images/dependencies.png)](docs/images/dependencies.png)

## Settings

- **Display** offers a resolution filter, window modes, refresh rate, VSync and an FPS counter. Choose Native for no wrapper limit, select a preset or type a custom FPS value. Existing configuration takes priority over the bundled 60 FPS windowed defaults.
- **[Resolutions](docs/images/resolutions.png)** filters the game's list of up to 100 display modes through Widescreen Fix. Choose a supported mode such as 3440×1440 or 5120×2160 (5K2K), then confirm it in the game's video menu. Select All supported modes to clear the filter. The launcher leaves the binary game profile intact.
- **Graphics** controls field of view, console gamma, anti-aliasing and filtering. Disable MSAA here and in the game when using SMAA.
- **Mods** switches Widescreen Fix, DxWrapper and DSOAL on or off. Only matching bundled binaries are renamed. Keep DxWrapper and its Direct3D 9 wrapper enabled for FPS and display overrides.
- **Driving** adjusts mouse look, camera return and turn signals. Free look replaces the side and rear view controls. Click a signal key field and press a key to rebind it.
- **Controller** becomes active when a compatible XInput gamepad is connected. Adjust vibration, stick and trigger dead zones, right stick Y inversion and trigger swapping. Live readings show raw input. Non-default settings use a temporary XInput adapter. Reset the controller settings if another XInput override is installed.
- **Wheel** becomes active for recognized USB wheels with a DirectInput configuration. Edit the default driving buttons. Existing profiles may require in-game rebinding. Wheel recognition is limited to known hardware IDs and devices reporting the driving simulator usage.
- **Audio** controls OpenAL Soft output, sample rate, stereo encoding, HRTF, resampling, limiting and EAX.

## Local saves and recovery

**Saves** holds profiles, Config.DPLUser and controller preferences.  During play the launcher temporarily redirects Documents/My Games/Driver Parallel Lines to Saves with a junction. It moves any ordinary local profile folder aside and restores it after the game exits. A different existing junction blocks launch.

Keep the drive connected. After an interruption, reopen the same launcher from the same path before moving the folder. **Saves** lets you open, back up and restore your profiles. Select a snapshot's Saves folder to restore it. Restoring replaces the whole Saves folder after creating a safety copy. Mod settings are left unchanged. Never share Saves or Backups.

## Required separately

- A working Windows PC installation of Driver: Parallel Lines, including its original files and libraries. The game is not included.
- Windows 10 or 11 with [Microsoft .NET Framework 4.8 or later](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48) for Windows Forms and System.Drawing.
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

## Building and verification

Use Windows PowerShell 5.1 and the .NET Framework C# compiler. Run `Source\build.ps1` from the extracted release. It reads resources from the adjacent **Driver PL Launcher.exe** and builds **Source/public/Driver PL Launcher.exe**. For a source checkout, put the release executable in the repository root first. To rebuild the controller adapter from source, compile Source/Controller.cpp with `cl /O2 /MT /EHsc /LD Controller.cpp` in an x86 Visual Studio developer shell inside Source before running the build script.

The previous launcher was tested with isolated profiles and a simulated game process. Checks covered device detection, the 5K2K filter, custom FPS settings, audio, component switches, local save redirection, recovery and restore. Version 1.0 was tested in gameplay. Full gameplay and physical wheel testing for 1.2 remain unverified.

Independent community project by **SkyforgerPT**. Driver: Parallel Lines and the original game artwork belong to their respective owners.

## Build the WinUI 3 interface

Install the .NET 8 SDK and a Windows SDK. Run `dotnet publish UI/Hub.csproj -c Release -o LauncherUI` on Windows x64. Keep the published folder beside the launcher executable. Source builds use the game-specific build steps above.
