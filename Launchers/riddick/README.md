# The Chronicles of Riddick Toolkit Launcher 1.1

**by SkyforgerPT** · Windows x64 · [Download Riddick-Toolkit-Launcher-1.1.zip](https://github.com/marcomartins20/riddick-toolkit-launcher/releases/download/v1.1.0/Riddick-Toolkit-Launcher-1.1.zip) · [Release notes](https://github.com/marcomartins20/riddick-toolkit-launcher/releases/tag/v1.1.0) · [Screenshots](#screenshots)

Manage Escape from Butcher Bay and Assault on Dark Athena, ultrawide support, compatibility fixes and controller fallback. Keep local profiles and progress under `Saves`.

## Graphics and startup

**Skip studio logos** shortens startup. Adjust anisotropic filtering to sharpen distant surfaces. Choose anti-aliasing or ambient occlusion, as the game does not support both at once.

## Windows 11 interface

Extract the complete ZIP into the game folder. Keep **Riddick Toolkit Launcher.exe** beside **LauncherUI**. When upgrading, close the previous version and move its old launcher executable out of the game folder. Preserve Saves, profiles, mod originals and game files. The WinUI 3 interface includes synchronized sliders, numeric fields, explicit On and Off labels, game artwork and controller instructions.

## Updates

Open **Dependencies** to check local components and **Updates → Check for updates** to contact publishers. Installed buttons are disabled when no installation is needed. A local file without readable version metadata shows **Version unknown**. Online checks can be unavailable while local play remains accessible. Newer upstream mods may require compatibility testing. Grouped libraries show the lowest detected version.

The toolkit checks stable GitHub releases and verifies the ZIP digest before updating the interface and updater. A recovery copy stays in LauncherUpdates. A new game-specific executable or a runtime change requires a complete ZIP upgrade. For controller setup, connect the device and open Controller before starting the game.

## Setup

1. Start with a working, legally installed copy of the 2009 collection in a writable local NTFS folder. Keep the original game binaries. The separate 2004 Butcher Bay release uses a different engine layout.
2. Extract **Riddick Toolkit Launcher.exe** next to **System**, **LauncherContent** and **Content**. Keep the SDL license. Windows needs .NET Framework 4.8 or later and an OpenGL-capable driver. Use a short parent directory such as a Games folder near the drive root.
3. Open **System check**. If the Windows profile already contains progress, import the missing files when prompted or use **Saves & profiles**. Otherwise, create a profile in the game and return to the launcher.
4. Keep **Short launch path** enabled. If the game reports a GLSL error, enable **Modern OpenGL fix** under **Mods & fixes**. For desktop switching, try **Display → Borderless desktop**. Click **Play game** and leave the launcher running. The game language is set to English.
5. On exit, the launcher restores the original Windows folders. Exit both applications before moving or renaming the game. To update the launcher, replace its executable and keep the data folders.

## Screenshots

### Overview

![Overview](media/Overview.png)

### Display

![Display](media/Display.png)

### Graphics

![Graphics](media/Graphics.png)

### Mods & fixes

![Mods & fixes](media/Mods.png)

### Mouse & keys

![Mouse & keys](media/Mouse.png)

### Controller

![Controller](media/Controller.png)

### Audio & story

![Audio & story](media/Audio.png)

### Saves & profiles

![Saves & profiles](media/Profiles.png)

### System check

![System check](media/System.png)

### Dependencies

![Dependencies](media/Dependencies.png)

### Updates

![Updates](media/Updates.png)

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

Publish UI/Hub.csproj with .NET 8 and Windows App SDK, or run `Build-Toolkit.ps1` against the extracted release runtime. Keep ToolkitUpdate.exe under LauncherUI. The game adapter retains its original internal build identifier. The visible toolkit version is 1.1.