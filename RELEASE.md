# Driver Parallel Lines Launcher 1.2 · SkyforgerPT

Bundled widescreen and audio fixes, 5K2K, borderless mode and FPS controls. This release brings a Windows 11 interface built with WinUI 3, game-specific colors, Mica and animated navigation.

[Download the Windows x64 ZIP](https://github.com/marcomartins20/driver-parallel-lines-launcher/releases/download/v1.2/DPL-Launcher-1.2-EN.zip) · [Setup and controls](https://github.com/marcomartins20/driver-parallel-lines-launcher/tree/v1.2#readme)

![Driver PL launcher](https://raw.githubusercontent.com/marcomartins20/driver-parallel-lines-launcher/v1.2/docs/images/display.png)

## Install and upgrade

1. Close the game and complete any interrupted session in the old launcher. Back up your game and profiles.
2. Extract the whole ZIP beside the game. Keep `LauncherUI` next to **Driver PL Launcher.exe**.
3. Open **Dependencies** and review detected components. Use the launcher every time to keep progress local in `Saves`.

The launcher restores missing bundled components on startup. Use **Components** for Widescreen Fix, DxWrapper and DSOAL. For borderless mode, keep DxWrapper enabled and choose **Display → Borderless fullscreen**. Use **Dependencies** to check Microsoft x86 runtimes.

![Dependency checks](https://raw.githubusercontent.com/marcomartins20/driver-parallel-lines-launcher/v1.2/docs/images/dependencies.png)

## Verification

WinUI navigation and page rendering were checked in an isolated installation. Tests covered 5K2K, FPS and audio preferences, restoring a profile, toggling components and a simulated game session. Physical controller and wheel testing remains open. The ZIP contains no game installation or player saves.
