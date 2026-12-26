﻿# Driver San Francisco Launcher 1.3

**Launcher by SkyforgerPT**

**Ultrawide Fix · 5K2K · Local Portable Saves · FPS limiter · Controller and wheel settings**

Windows launcher for Driver: San Francisco v1.04. Your progress, replays, controls and graphics settings travel with the game in the **Saves** folder next to **Driver.exe**.

[Download Driver SF Launcher 1.3](https://github.com/marcomartins20/driver-san-francisco-launcher/releases/tag/v1.3)

**DSF-Launcher-1.3-EN.zip** includes the Windows launcher, DxWrapper, the controller adapter, source and license information. The original game and five optional mods are supplied separately. No compiler is needed to play.

Version 1.3 fixes switch backgrounds and keyboard focus outlines on the Display, Mods, Controller and Wheel tabs.

[View all 6 launcher tabs](#screenshots)

## Windows 11 interface

**WinUI 3 · 1.3 · SkyforgerPT**  
[Download DSF-Launcher-1.3-EN.zip](https://github.com/marcomartins20/driver-san-francisco-launcher/releases/download/v1.3/DSF-Launcher-1.3-EN.zip) · [Release notes](https://github.com/marcomartins20/driver-san-francisco-launcher/releases/tag/v1.3)

Extract the **entire ZIP** into the game directory. Keep **Driver SF Launcher.exe** and **LauncherUI** together. The x64 UI includes its .NET and Windows App SDK runtimes. The game settings engine uses .NET Framework 4.8. If the UI folder is missing, the previous settings window opens for recovery.

Open **Dependencies** before the first launch. **Refresh** checks again. For a missing Microsoft runtime, use **Download**, then **Install…** and select the signed setup file. Complete the publisher's prompts. File detection checks presence and does not guarantee a working driver.

Use **Display → Borderless** for a desktop-sized window. **Dependencies** lists all five supported community mods. Select **Download**, extract the author’s archive and choose **Install…**. The launcher checks each file against the supported SHA-256 digest before importing it. Apply your selection in **Mods**. Unknown builds are protected.

The resolution menu includes modes reported by the primary display alongside common ultrawide and 5K2K presets. Native XInput is preferred. When XInput is absent, a detected legacy joystick can use the optional arrow key, Enter and Escape mapping while the game has focus. Disable competing input mappers. The interface follows the Windows animation setting. Mica depends on Windows transparency settings.

**Local saves** live under `Saves` beside the launcher. With the game closed, a legacy save directory is renamed on first start. If both directories contain data, back them up and reconcile them before launching. Finish any interrupted game session with your previous launcher before upgrading.

## Play

1. Extract the ZIP and place **Driver SF Launcher.exe** beside **Driver.exe** in a writable local folder. Keep the English game resources installed.
2. In **Display**, choose a display mode or type a supported resolution such as `5120 x 2160`. With the compatible patch available, changing the resolution selects the ultrawide fix for wide formats and restores the original executable for 16:9. You can turn the fix off under **Mods**.
3. Choose **Enable compatible mods** to turn on available components. **Save** applies your choices. Reopen the launcher to discard pending edits. **Play** saves and starts the game.
4. Use **Driver SF Launcher.exe** every time. Starting Driver.exe directly bypasses portable saves.

Save and Play configure English menus, subtitles, dialogue and video audio. The subtitle display switch remains an in-game setting.

## Screenshots

Select a screenshot to open it at full size. Controller and wheel tabs are shown without connected hardware.

| Display | Mods |
| --- | --- |
| [![Driver SF Launcher — Display](docs/images/display.png)](docs/images/display.png) | [![Driver SF Launcher — Mods](docs/images/mods.png)](docs/images/mods.png) |

| Controller | Wheel |
| --- | --- |
| [![Driver SF Launcher — Controller](docs/images/controller.png)](docs/images/controller.png) | [![Driver SF Launcher — Wheel](docs/images/wheel.png)](docs/images/wheel.png) |

| Saves | Dependencies |
| --- | --- |
| [![Driver SF Launcher — Saves](docs/images/saves.png)](docs/images/saves.png) | [![Driver SF Launcher — Dependencies](docs/images/dependencies.png)](docs/images/dependencies.png) |

## Display and controls

The launcher reads the original artwork and logo from the game's media folder. The display panel includes resolution, fullscreen, VSync, precise VSync, render quality, anti-aliasing and radial blur.

| Format | Presets |
| --- | --- |
| Standard | 1280×720, 1366×768, 1600×900, 1920×1080, 2560×1440, 3200×1800, 3840×2160, 5120×2880, 7680×4320 |
| Ultrawide | 2560×1080, 3440×1440, 3840×1600, **5120×2160 (5K2K)** |
| Super ultrawide | 3840×1080, 5120×1440, 7680×2160 |

Use a mode supported by both the game and your display. The aspect adjustment requires the 3440×1440 patch listed below and its matching original executable. Other ultrawide modes are experimental. They change the aspect ratio while retaining the patch's camera settings. HUD and cutscene framing may vary.

### Frame rate and input

Under **Display**, choose Native (up to 120 FPS) or a 30, 60, 75, 90, 100 or 120 FPS limit. The optional FPS counter works independently. VSync and hardware limits can reduce the actual rate. Native with the counter off leaves the Direct3D path unchanged.

**Controller** lights up when Windows detects an XInput gamepad. Set vibration strength, stick and trigger dead zones, right stick Y inversion and trigger swapping. The live indicators show raw input. Settings apply to all connected XInput pads on the next launch. Reset controller and choose Save to restore standard input. The original game handles button mappings.

**Wheel** is available only when Windows reports a matching USB hardware ID. It reads ForceFeedback.ini profiles from the Input folder. Choose your device ID before changing steering, pedals or feedback effects. Save writes only changed profiles and backs up the old files under Backups. To undo wheel changes, copy the matching Input profile back with the game closed. Use the in-game controls menu for key bindings.

The launcher polls devices while open. Frame and controller preferences are stored in Saves/Launcher.ini. During play the launcher temporarily loads DxWrapper for the limiter or counter and passes rendering through the existing shader fix when enabled. Non-default controller settings use a local 32-bit XInput adapter. Unrelated overrides block setup. After an interrupted session, reopen the same launcher before changing any files.

## Local saves and recovery

During play the launcher temporarily redirects the game's Documents folder to the local **Saves** folder using a Windows junction. An existing regular Documents save folder is set aside and restored after exit. Existing unrelated junctions stop launch. If interrupted, reopen the launcher from the same location before moving the game.

To import a previous profile, copy the contents of your game-specific Documents folder into Saves with the launcher closed. Keep a separate backup first.

**Saves** opens Saves and Backups and lets you create or restore a snapshot. Select the snapshot's Saves folder containing autosave.dat. Restoring replaces the entire portable profile after making a safety copy. Automatic backups include replays and can grow large. Review older copies periodically.

## Optional mods

Place your own modded files in **Mods/Enabled** next to Driver.exe, preserving the paths in the table. For example, put the already patched 3440×1440 executable at **Mods/Enabled/Driver.exe**. Use trusted files and keep a separate backup. Restart the launcher to detect manually added files.

The launcher saves matching originals under **Mods/Original** before replacement. If you already installed a supported mod, supply its unmodified counterpart there to allow reversal. Unsupported game builds can use standard launcher features without patching. The exact supported file hashes are listed in KnownFiles.cs. A mismatch prevents file replacement.

| Mod | Path under Mods/Enabled |
| --- | --- |
| [3440×1440 Ultrawide Fix](https://community.pcgamingwiki.com/files/file/1987-driver-san-francisco-ultrawide-fix/) | Driver.exe |
| [Shiny Roads](https://www.nexusmods.com/driversanfrancisco/mods/14) | Install/san_francisco.dngc |
| [Uplay & Deluxe Events](https://community.pcgamingwiki.com/files/file/3323-driver-san-francisco-uplay-deluxe-events/) | media/ScriptsLuaScripts.fchunk |
| [Post Process Re-Enabled](https://www.nexusmods.com/driversanfrancisco/mods/6) | media/SfxMisc.fchunk |
| [Character Skin and Cloth Fix](https://www.nexusmods.com/driversanfrancisco/mods/13) | d3d9.dll, DX9Settings.ini and shaderoverride/PixelShaders/{CBD12B2F,CCDC84BE}.txt |

### Credits

Launcher design, portable integration and resolution selector by **SkyforgerPT**. Original projects are linked in the table above.

- **alrayes_brn** — Ultrawide Fix
- **mlleemiles** — Shiny Roads and Character Skin and Cloth Fix
- **mlleemiles and Soapy** — Post Process Re-Enabled
- **Patrxgt** — Uplay & Deluxe Events

- **elishacloud and contributors** — [DxWrapper](https://github.com/elishacloud/dxwrapper) for frame pacing and the FPS counter. Its license is extracted as DxWrapper-LICENSE.txt.

## Rebuild the public launcher

On Windows with .NET Framework 4.8, run **Source/build-release.ps1** from the extracted release. It reads the three runtime resources from the adjacent release executable. In a source checkout, use the -ReleaseExe argument with the full path to the release executable.

## Build a private copy with embedded mods

1. Use Windows 10 or 11, Visual Studio C++ Build Tools, the Windows SDK and the .NET Framework 4.x C# compiler. Open an x86 Native Tools command prompt and start Windows PowerShell inside it. Create **inputs** next to build.ps1.
2. Copy the modded files listed above into inputs, preserving subfolders. For each of the first four files, place its unmodified v1.04 counterpart alongside it with **.bak** appended, for example **inputs/Driver.exe.bak**. Verify that each pair belongs to the same game build. Use only trusted components.
3. Place the 32-bit DxWrapper library at **inputs/dxwrapper.dll** and its license at **inputs/dxwrapper.txt**. Use the full library with Direct3D 9 exports. Run `.\build.ps1` from PowerShell. Optionally supply your own icon.ico. Copy the resulting Driver SF Launcher.exe into the game directory.
4. Keep generated files private. The launcher embeds compressed differences and shader components. Respect each author's distribution terms.

The launcher compares SHA-256 hashes before changing managed files and verifies patched output before replacement. Unrecognized versions block changes. The shader fix needs its DLL, configuration and shaders on disk while enabled. Disabling it removes the recognized DLL and leaves the settings and shaders available.

## Verification

The previous public build passed standalone and local-mod tests. Tested on an isolated local copy with all four file pairs and the shader components. Applying and reversing the patches reproduced the expected hashes. Save redirection, Documents restoration, profile backup and restore, and English configuration passed local checks. Version 1.1 passed preset selection checks and file-level switching from 3440×1440 to 5120×2160, then to 1920×1080 and back to 3440×1440. Both original executable hashes matched on return. Version 1.2 was tested with an isolated Direct3D 9 benchmark and the shader fix loaded. All six targets measured within 1 FPS. The controller adapter read a connected XInput pad. Input transforms were also checked using simulated values. Full gameplay, wheel hardware and visual results still need in-game verification.

## Build the WinUI 3 interface

Install the .NET 8 SDK and a Windows SDK. Run `dotnet publish UI/Hub.csproj -c Release -o LauncherUI` on Windows x64. Keep the published folder beside the launcher executable. Source builds use the game-specific build steps above.
