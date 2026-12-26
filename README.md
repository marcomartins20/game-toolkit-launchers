﻿# Riddick Launcher

**SkyforgerPT** · Windows 10 / 11 x64 · **1.0** · English

[Download the Windows ZIP](https://github.com/marcomartins20/riddick-launcher/releases/download/v1.0.0/Riddick-Launcher-1.0-EN.zip) · [Release notes](https://github.com/marcomartins20/riddick-launcher/releases/tag/v1.0.0) · [Setup](#setup) · [Troubleshooting](#troubleshooting) · [Checksums](SHA256SUMS.txt)

Launch **Escape from Butcher Bay** and **Assault on Dark Athena** from the 2009 PC collection. Choose a campaign in the game's own menu. The launcher keeps saves beside the game, checks the engine and includes a short-path workaround for a Solidshield startup failure.

[View all 10 launcher tabs](#screenshots)

## Windows 11 interface

**WinUI 3 · 1.0 · SkyforgerPT**  
[Download Riddick-Launcher-1.0-EN.zip](https://github.com/marcomartins20/riddick-launcher/releases/download/v1.0.0/Riddick-Launcher-1.0-EN.zip) · [Release notes](https://github.com/marcomartins20/riddick-launcher/releases/tag/v1.0.0)

Extract the **entire ZIP** into the game directory. Keep **Riddick Launcher.exe** and **LauncherUI** together. The x64 UI includes its .NET and Windows App SDK runtimes. The game settings engine uses .NET Framework 4.8. If the UI folder is missing, the previous settings window opens for recovery.

Open **Dependencies** before the first launch. **Refresh** checks again. For a missing Microsoft runtime, use **Download**, then **Install…** and select the signed setup file. Complete the publisher's prompts. File detection checks presence and does not guarantee a working driver.

Check **Dependencies** for SDL, OpenGL, legacy DirectX and CUbe UW. Open **System check** for game files and portable storage. **Mods & fixes** links to the author and can install the optional CUbe UW archive. Both campaigns use `Saves/SaveGames`. Keep the short launch path enabled if Solidshield reports an initialization error.

The resolution menu includes modes reported by the primary display alongside common ultrawide and 5K2K presets. Use the SDL fallback only when native controls need it. The interface follows the Windows animation setting. Mica depends on Windows transparency settings.

**Local saves** live under `Saves` beside the launcher. With the game closed, a legacy save directory is renamed on first start. If both directories contain data, back them up and reconcile them before launching. Finish any interrupted game session with your previous launcher before upgrading.

## Setup

1. Start with a working, legally installed copy of the 2009 collection in a writable local NTFS folder. Keep the original game binaries. The separate 2004 Butcher Bay release uses a different engine layout.
2. Extract **Riddick Launcher.exe** next to **System**, **LauncherContent** and **Content**. Keep the SDL license. Windows needs .NET Framework 4.8 or later and an OpenGL-capable driver. Use a short parent directory such as a Games folder near the drive root.
3. Open **System check**. If the Windows profile already contains progress, import the missing files when prompted or use **Saves & profiles**. Otherwise, create a profile in the game and return to the launcher.
4. Keep **Short launch path** enabled. If the game reports a GLSL error, enable **Modern OpenGL fix** under **Mods & fixes**. For desktop switching, try **Display → Borderless desktop**. Click **Play game** and leave the launcher running. The game language is set to English.
5. On exit, the launcher restores the original Windows folders. Exit both applications before moving or renaming the game. To update the launcher, replace its executable and keep the data folders.

## Screenshots

Select a screenshot to open it at full size. Controller availability depends on the connected device.

| Overview | Display |
| --- | --- |
| [![Riddick Launcher — Overview](media/Overview.png)](media/Overview.png) | [![Riddick Launcher — Display](media/Display.png)](media/Display.png) |

| Graphics | Mods & fixes |
| --- | --- |
| [![Riddick Launcher — Graphics](media/Graphics.png)](media/Graphics.png) | [![Riddick Launcher — Mods & fixes](media/Mods.png)](media/Mods.png) |

| Mouse & keys | Controller |
| --- | --- |
| [![Riddick Launcher — Mouse & keys](media/Mouse.png)](media/Mouse.png) | [![Riddick Launcher — Controller](media/Controller.png)](media/Controller.png) |

| Audio & story | Saves & profiles |
| --- | --- |
| [![Riddick Launcher — Audio & story](media/Audio.png)](media/Audio.png) | [![Riddick Launcher — Saves & profiles](media/Profiles.png)](media/Profiles.png) |

| System check | Dependencies |
| --- | --- |
| [![Riddick Launcher — System check](media/System.png)](media/System.png) | [![Riddick Launcher — Dependencies](media/Dependencies.png)](media/Dependencies.png) |

## Display and performance

- Fullscreen mode offers standard and ultrawide presets up to 5120 × 2880, including 5120 × 2160 (5K2K). The refresh dropdown uses Windows display modes. The engine can fall back to another mode. Desktop modes use the current screen.
- VSync, texture levels, filtering, shadows, motion blur, brightness and gamma are configurable. Choosing anti-aliasing disables ambient occlusion and vice versa.
- Compatible NVIDIA installations expose a per-game frame limiter and threaded optimization through the driver. **Driver default** restores the NVIDIA default for that setting. Changes require confirmation and persist on the PC. The launcher does not edit the global profile. Other GPUs can use VSync or the vendor control panel.
- The system check compares six engine files to one reference GOG installation. A different build can still work. Never replace a game executable simply because the hash differs.

## Mods and troubleshooting

File switches apply immediately while the game is closed. Keep a separate backup before experimenting. The launcher recognizes specific file revisions and protects unfamiliar edits. The OpenGL fix adjusts two shader calls. The film grain switch changes the final image pass. Neutral color grading parks the original texture. Skip studio logos and the pause-menu developer shortcut are experimental. Use developer options offline.

**Optional CUbe UW** by mvico adds resolution support and centered subtitles. Open the [author's page](https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/7?tab=files), download the original ZIP and choose **Install ZIP**. Review the file list before confirming. Community libraries run inside the game. Only use a trusted original archive. The importer accepts a restricted set of filenames and folders and refuses conflicts. Modified files are protected on removal. Enable borderless mode in only one place. The archive is separate and has not been tested end to end.

## Troubleshooting

| Symptom | First steps |
| --- | --- |
| Solidshield module init error | Keep the short path enabled. The launcher creates a temporary NTFS junction beside the game. Check dvm.dll and repair missing files through your own installer. A short parent folder helps. No activation files, protection drivers or replacement executables are supplied. |
| GLSL_LoadSRC error | Check the modern OpenGL switch and update the graphics driver. On NVIDIA, try threaded optimization off for the game. |
| Crash when switching to the desktop | Try Borderless desktop, remove conflicting overlays and keep the monitor at its native resolution. |
| Black screen or bad refresh rate | Choose the safe preset for 1920 × 1080 at 60 Hz. Try application DPI scaling or XP SP3 mode one at a time. |
| XInput 1.3 missing | Under System check, download Microsoft's [DirectX Web Setup](https://www.microsoft.com/en-us/download/details.aspx?id=35) and select dxwebsetup.exe. The launcher checks the signature and publisher before requesting confirmation. |
| Missing English assets, commentary or engine files | Repair the game from your library. The commentary toggle requires the voice packs and a completed Butcher Bay campaign. |
| Interrupted session | Close DarkAthena.exe and reopen the same launcher from its original path. It checks its session markers and only removes matching junctions. Preserve any RiddickLauncher-held folders until the original data has been recovered. |

## Controls and audio

Connect a mapped controller before launch to unlock **Controller**. Start with native game input. Use the live test to check sticks and buttons. If native input fails, **Controller fallback** translates SDL input to default PC controls while the game has focus. It uses digital movement and mouse aiming. Remap buttons and paddles, adjust dead zone and aim speed, or invert the vertical axis. Custom game key bindings can change the results. Disable other remappers if input doubles. Fallback does not add rumble or controller prompts.

## Portable data

| Folder | Contents |
| --- | --- |
| `Saves/SaveGames` | Local profiles, chapters and checkpoints for both campaigns |
| `! Portable Config` | English Environment.cfg and graphics settings |
| `RiddickData` | Local launcher preferences, SDL runtime, original mod files and session markers |
| `RiddickData/Backups` | Verified snapshots before launch, settings changes, import and restore |

During play, the two dedicated Atari game folders in Local and Roaming AppData point to the portable data. Other games keep their own folders. **Import** copies missing files only. **Restore** overwrites matching files while keeping extra files and creates a snapshot first. Backups accumulate until you archive them. Game binaries and NVIDIA driver settings are outside these snapshots.

## Test coverage

On the reference Windows PC, the original long path produced a Solidshield module error even with elevation. Using the short alias reached gameplay without elevation. A fullscreen desktop switch was reported to crash. A 100-second borderless test at 3440 × 1440 registered background and foreground states and exited with code 0. This does not establish long-session stability.

Local tests covered config and profile restoration, junction cleanup, shader and menu round trips, controller translation with simulated input, and reading the NVIDIA profile. Physical gamepads, driver writes, other ultrawide modes, every mod in live gameplay and third-party installers remain unverified.

## Build and credits

Run **build.cmd** on Windows with the .NET Framework 4.8 compiler and WPF. The unsigned executable embeds [SDL 3.4.22](https://github.com/libsdl-org/SDL/releases/tag/release-3.4.22) and its [license](SDL-LICENSE.txt). Game artwork loads from the user's own LauncherContent folder. No game files or player profiles are distributed.

Launcher by **SkyforgerPT**. Original game by Starbreeze Studios. Game images and trademarks belong to their respective owners. Independent community project. Technical references include [PCGamingWiki](https://www.pcgamingwiki.com/wiki/The_Chronicles_of_Riddick%3A_Assault_on_Dark_Athena), [Modern Drivers Fix](https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/6), [CUbe UW by mvico](https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/7) and the [NVIDIA settings API](https://github.com/NVIDIA/nvapi).

## Build the WinUI 3 interface

Install the .NET 8 SDK and a Windows SDK. Run `dotnet publish UI/Hub.csproj -c Release -o LauncherUI` on Windows x64. Keep the published folder beside the launcher executable. Source builds use the game-specific build steps above.
