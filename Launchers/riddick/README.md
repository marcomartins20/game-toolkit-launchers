# The Chronicles of Riddick Toolkit Launcher

[Game Toolkit Launchers](../../README.md) · SkyforgerPT · Windows x64 · [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/riddick-v1.2.1)

Play **Escape from Butcher Bay** and **Assault on Dark Athena** from the 2009 collection. Choose a fullscreen resolution from your display’s own list, apply the general preset and keep both campaigns’ profiles and progress under `Saves`. The launcher also manages graphics, startup logos, controller fallback, backups and optional fixes.

**Version 1.2.1** · [Portable configuration](#portable-data) · [Display and performance](#display-and-performance) · [Upgrade from 1.1](#updates) · [Screenshots](#screenshots)

## Graphics and startup

The experimental **Skip studio logos** option sends compatible installations to the main menu. You can restore the original startup sequence in **Mods & fixes**. Adjust anisotropic filtering to sharpen distant surfaces. Choose anti-aliasing or ambient occlusion, as the game does not support both at once.

## Windows 11 interface

The shared skull icon now appears on the launcher executable, in the title bar and on the Windows taskbar. The sidebar keeps Riddick’s artwork and amber accents. Both campaigns use the same launcher.

Extract the complete ZIP into the game folder. Keep **Riddick Toolkit Launcher.exe** beside **LauncherUI**. When upgrading, close the previous version and move its old launcher executable out of the game folder. Preserve Saves, profiles, mod originals and game files. The WinUI 3 interface includes synchronized sliders, numeric fields, explicit On and Off labels, game artwork and controller instructions.

## Updates

Open **Dependencies** to check local components and **Updates → Check for updates** to contact publishers. Installed buttons are disabled when no installation is needed. A local file without readable version metadata shows **Version unknown**. Online checks can be unavailable while local play remains accessible. Newer upstream mods may require compatibility testing. Grouped libraries show the lowest detected version.

**Upgrading from 1.1** — The simplest upgrade is to close the game and launcher, back up your data and extract the complete ZIP over the launcher files. Keep `Saves`, `! Portable Config` and `RiddickData`. The old updater only installs the interface and updater. If the launcher says **Update incomplete** after restarting, go to **Updates → Check for updates → Finish update**. The second download installs the game-specific executable too. If your copy uses the original repository, use the ZIP.

**From 1.2.0 onwards** — The launcher checks the stable Riddick release and verifies its ZIP against the SHA-256 digest on GitHub. It backs up the executable, interface and updater in `LauncherUpdates` before replacing them. Use the complete ZIP when a new runtime is required.

## Setup

1. Start with a working, legally installed copy of the 2009 collection in a writable local NTFS folder. Keep the original game binaries. The separate 2004 Butcher Bay release uses a different engine layout.
2. Extract **Riddick Toolkit Launcher.exe** next to **System**, **LauncherContent** and **Content**. Keep the SDL license. Windows needs .NET Framework 4.8 or later and an OpenGL-capable driver. Use a short parent directory such as a Games folder near the drive root.
3. Open **System check**. If the Windows profile already contains progress, import the missing files when prompted or use **Saves & profiles**. Otherwise, create a profile in the game and return to the launcher.
4. Keep **Short launch path** enabled. If the game reports a GLSL error, enable **Modern OpenGL fix** under **Mods & fixes**. Open **Display**, choose a **Fullscreen resolution** and apply the **General preset**. Click **Play** and leave the launcher running. The game language is set to English.
5. On exit, the launcher restores the original Windows folders. Exit both applications before moving or renaming the game. For upgrades, follow the [update instructions](#updates).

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

In **Display**, choose **Fullscreen resolution** and select **General preset → Use preset**, then **Save** or **Play**. The general preset keeps the chosen resolution. Switching from a desktop window uses the current desktop size unless you select another resolution first. **Active** means the stored settings match. **Selected** indicates pending edits. If the NVIDIA profile is unavailable, **Use video only** applies the graphics choices.

The preset uses the Windows desktop refresh rate when the selected resolution supports it. Otherwise it chooses the highest listed rate below it, or the lowest available rate if every option is higher. The NVIDIA frame limit follows that rate. A 165 Hz desktop gives a 165 FPS cap and a 120 Hz desktop gives a 120 FPS cap when those modes are available. The limit sets a ceiling. Actual frame rates can be lower. The launcher leaves the desktop mode unchanged.

| Setting | Recommended choice and reason |
| --- | --- |
| Display | Fullscreen, supported refresh rate, automatic aspect, application DPI scaling and **Keep launcher resolution** on. Changing resolution or aspect during play can shift, stretch or crop the image. Exit first and relaunch after choosing a preset. |
| Frame rate | The Riddick NVIDIA limit matches the selected refresh in the general preset. If audio drops out or gravity feels wrong in the Gravity Generator section, try 60 FPS while keeping the display at its usual refresh rate. |
| Threaded optimization | Keep **Driver default**. Forcing Off produced more long frames in a short comparison. |
| Vulkan / OpenGL present method | The general preset uses **Driver default**. Forcing Prefer native produced no clear improvement in the local comparison. [PCGamingWiki](https://www.pcgamingwiki.com/wiki/The_Chronicles_of_Riddick%3A_Assault_on_Dark_Athena) also reports stuttering with layered DXGI presentation. |
| Vertical sync | Off. VSync at 60 Hz can add mouse delay. Tearing is possible with VSync off. |
| Graphics | Highest textures, full game filtering and character shadows on. AA and SSAO are both off to reduce load. Blur and depth of field share one switch and are off for clarity. |

**Limits of the preset.** Stutters were still visible. No setting guarantees smooth play. **Unlock risky settings** in Display or Graphics temporarily enables grayed controls on both pages. The padlock prevents accidental launcher changes. It cannot block in-game menus. Locking again keeps pending changes. Save, Play and reloading settings restore the lock. Reapplying the preset restores its graphics, frame limit and driver defaults at your chosen resolution.

### NVIDIA game profile

Open **Display**, enable **Unlock risky settings**, and choose **Vulkan / OpenGL present method** under **NVIDIA GAME PROFILE**. Use **Save** or **Play** to apply the choice for DarkAthena.exe. Manual resolution changes preserve your presentation choice. Applying the general preset explicitly removes the game overrides for presentation and threaded optimization.

| Choice | Effect |
| --- | --- |
| Driver default | Removes the Riddick override and inherits the driver setting. |
| Auto | Explicitly lets NVIDIA choose a presentation method for Riddick. |
| Prefer native | Requests native OpenGL presentation for this game. |
| Layered DXGI | Requests presentation through a DXGI swap chain. This can cause stutter in Riddick. |

The dropdown shows the selected value. A pending edit also shows the previously saved value below the label. Select the saved value again to undo one pending edit, or use **Discard changes** to undo all pending NVIDIA edits. **Refresh** reads the profile again. Unsupported drivers show **Unavailable** when the other NVIDIA controls are available.

Use **Frame rate limit → Off / no cap** to disable this NVIDIA cap, or **Driver default** to inherit global settings. Use a single limiter. Save or Play writes to the game profile on this PC. Driver changes persist outside portable backups. The launcher leaves global settings alone.

### Fullscreen resolution

**Display → Fullscreen resolution** lists the sizes Windows reports for the primary display, largest width first. Each size appears once. Select **Refresh** after changing displays. The list is available without unlocking advanced settings. **Refresh rate** remains separate and lists the frequencies for the selected size.

**Tested** marks 3440 × 1440 and 5120 × 2160 when the display supports them. The label refers to in-game fullscreen size checks. Frame pacing, HUD placement and performance can vary. Other supported sizes, including 2560 × 1440, remain selectable without a label.

Changing resolution keeps graphics settings and uses automatic aspect. The active general preset matches the NVIDIA cap to the supported refresh rate. A custom cap stays unchanged. For 16:9 on an ultrawide panel, use aspect ratio scaling in the GPU control panel and expect side bars. Desktop modes use the current Windows resolution. Borderless is experimental. A 5K2K test returned a 5120 × 2101 client area, 59 pixels short.

- The system check compares six engine files to one reference GOG installation. A different build can still work. Never replace a game executable simply because the hash differs.

## Mods and troubleshooting

File switches apply immediately while the game is closed. Keep a separate backup before experimenting. The launcher recognizes specific file revisions and protects unfamiliar edits. The OpenGL fix adjusts two shader calls. The film grain switch changes the final image pass. Neutral color grading parks the original texture. Skip studio logos and the pause-menu developer shortcut are experimental. Use developer options offline.

**Optional CUbe UW** by mvico adds resolution support and centered subtitles. Open the [author's page](https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/7?tab=files), download the original ZIP and choose **Install ZIP**. Review the file list before confirming. Community libraries run inside the game. Only use a trusted original archive. The importer accepts a restricted set of filenames and folders and refuses conflicts. Modified files are protected on removal. Enable borderless mode in only one place. The archive is separate and has not been tested end to end.

## Troubleshooting

| Symptom | First steps |
| --- | --- |
| Solidshield module init error | Keep the short path enabled. The launcher creates a temporary NTFS junction beside the game. Check dvm.dll and repair missing files through your own installer. A short parent folder helps. No activation files, protection drivers or replacement executables are supplied. |
| GLSL_LoadSRC error | Check the modern OpenGL switch and update the graphics driver. Keep Threaded optimization at Driver default initially. |
| Crash when switching to the desktop | Exit before switching display modes. For frequent switching, unlock Display mode to try experimental Borderless desktop. Check the client size on the next launch. |
| Black screen or bad refresh rate | Unlock Display and use Safe video mode for recovery at 1920 × 1080 and 60 Hz. Try application DPI scaling or XP SP3 mode one at a time. |
| XInput 1.3 missing | Under System check, download Microsoft's [DirectX Web Setup](https://www.microsoft.com/en-us/download/details.aspx?id=35) and select dxwebsetup.exe. The launcher checks the signature and publisher before requesting confirmation. |
| Missing English assets, commentary or engine files | Repair the game from your library. The commentary toggle requires the voice packs and a completed Butcher Bay campaign. |
| Interrupted session | Close DarkAthena.exe and reopen the same launcher from its original path. It checks its session markers and only removes matching junctions. Preserve any RiddickLauncher-held folders until the original data has been recovered. |

## Controls and audio

Connect a mapped controller before launch to unlock **Controller**. Start with native game input. Use the live test to check sticks and buttons. If native input fails, **Controller fallback** translates SDL input to default PC controls while the game has focus. It uses digital movement and mouse aiming. Remap buttons and paddles, adjust dead zone and aim speed, or invert the vertical axis. Custom game key bindings can change the results. Disable other remappers if input doubles. Fallback does not add rumble or controller prompts.

## Portable data

**First run after upgrading** — Leave the existing `! Portable Config` folder in place. The launcher backs up the old settings and moves them into `RiddickData/Config`. It removes the original parent only when empty. If both locations contain settings, compare the two copies and move the one you want to keep as a spare outside the game folder before reopening the launcher. Older snapshots still restore to the current location. Keep using 1.2.1 or later after the move.

| Folder | Contents |
| --- | --- |
| `Saves/SaveGames` | Local profiles, chapters and checkpoints for both campaigns |
| `RiddickData/Config` | `Environment.cfg`, including language, display and graphics settings |
| `RiddickData` | Local launcher preferences, SDL runtime, original mod files and session markers |
| `RiddickData/Backups` | Verified snapshots before launch, settings changes, import and restore |

During play, the two dedicated Atari game folders in Local and Roaming AppData point to the portable data. Other games keep their own folders. **Import** copies missing files only. **Restore** overwrites matching files while keeping extra files and creates a snapshot first. Backups accumulate until you archive them. Game binaries and NVIDIA driver settings are outside these snapshots.

## Test coverage

On the reference Windows PC, the original long path produced a Solidshield module error even with elevation. Using the short alias reached gameplay without elevation. A fullscreen desktop switch was reported to crash. A 100-second borderless test at 3440 × 1440 registered background and foreground states and exited with code 0. This does not establish long-session stability.

A launcher test selected each of the 27 sizes reported on the reference display and checked that only two carried the Tested label. The general preset was checked at 1920 × 1080, 3440 × 1440, 3840 × 2160 and 5120 × 2160 at 165 Hz with a 165 FPS cap and both driver overrides removed. Simulated desktop rates covered 60, 75, 120, 144, 165 and 240 Hz, including fallback to supported timings. Earlier gameplay checks matched the fullscreen client size at all four resolutions. A 20-second 5K2K sample at 165 Hz with a 60 FPS cap, VSync off, AA off and default threading averaged 59.6 FPS with a 30.95 ms 99th percentile frame time. Three displayed intervals exceeded 33.33 ms, compared with 24 with threading forced off. Scenes differed. These observations cannot isolate a single cause. The launcher now suspends repeated page draws during play and scans for controllers during play only when fallback is enabled. An isolated test verified the hub resumes after simulated exit. Gameplay timings predate this change.

Local tests covered config and profile restoration, junction cleanup, shader and menu round trips, controller translation with simulated input, and reading the NVIDIA profile. Isolated tests verified all four presentation choices in an unsaved NVIDIA session, the unsupported state, staging, cancellation, retention across resolution changes and restoration of driver defaults by the general preset. Physical gamepads, additional ultrawide modes, all mod combinations in live gameplay and third-party installers remain unverified.

## Build and credits

Run **build.cmd** on Windows with the .NET Framework 4.8 compiler and WPF. The unsigned executable embeds [SDL 3.4.22](https://github.com/libsdl-org/SDL/releases/tag/release-3.4.22) and its [license](SDL-LICENSE.txt). Game artwork loads from the user's own LauncherContent folder. No game files or player profiles are distributed.

Launcher by **SkyforgerPT**. Original game by Starbreeze Studios. Game images and trademarks belong to their respective owners. Independent community project. Technical references include [PCGamingWiki](https://www.pcgamingwiki.com/wiki/The_Chronicles_of_Riddick%3A_Assault_on_Dark_Athena), [Modern Drivers Fix](https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/6), [CUbe UW by mvico](https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/7), the [NVIDIA settings API](https://github.com/NVIDIA/nvapi) and the [NVIDIA Profile Inspector setting definitions](https://github.com/Orbmu2k/nvidiaProfileInspector/blob/master/nvidiaProfileInspector/CustomSettingNames.xml).

## Build the WinUI 3 interface

Publish UI/Hub.csproj with .NET 8 and Windows App SDK, or run `Build-Toolkit.ps1` against the extracted release runtime. Keep ToolkitUpdate.exe under LauncherUI. Run `build.cmd` to compile the matching `Riddick Toolkit Launcher.exe`. Check that the application and interface both report 1.2.2.
