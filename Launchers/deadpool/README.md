# Deadpool Toolkit Launcher

[Game Toolkit Launchers](https://github.com/marcomartins20/game-toolkit-launchers) · SkyforgerPT · Windows 11 x64 · [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/deadpool-v1.2.2) · [Download ZIP](https://github.com/marcomartins20/game-toolkit-launchers/releases/download/deadpool-v1.2.2/Deadpool-Toolkit-Launcher-1.2.2.zip)

Version **1.2.2** shows the original field of view beside both camera controls and prevents a black screen with forced 8× MSAA at 5120 × 2160 in borderless mode. The launcher keeps portable saves, live camera adjustments and reversible startup logo skipping.

[Setup](#installation) · [Camera controls](#ultrawide) · [Save recovery](#saves-and-recovery) · [Screenshots](#screenshots)

## Installation

1. Close the game and launcher. Back up your game folder before upgrading. Extract the **complete ZIP** beside the existing **Binaries** and **TransGame** folders. Keep LauncherUI, Components and Flawless Widescreen together.
2. Run **Deadpool Toolkit Launcher.exe**. Check **Dependencies** for the game’s 32-bit libraries. Use the Microsoft setup prompts if needed and press **Refresh**.
3. Pick a resolution and window mode under **Display**. **Save** records your choices. **Play** saves first, backs up progress and starts Deadpool. Leave the toolkit running until the game exits. Use the **--play** argument to start with saved settings.

You need your own PC installation with Binaries/DP.exe. The ZIP contains the toolkit and support files only. Keep the original game language resources.

## Ultrawide

Turn on **Display → Ultrawide fix** and choose an ultrawide resolution. **Mods → Ultrawide method → Automatic** uses the built-in camera on the supported executable. It selects Flawless Widescreen for other executables or an unavailable native module. If the native camera reports a startup error or fails to load during a session lasting at least 20 seconds, Automatic uses Flawless Widescreen on the next launch. Select **Built-in FOV** to retry. A ready camera that sees no ultrawide frames does not trigger a switch. The built-in check uses the complete executable hash and the expected camera layout. A matching build number alone does not establish compatibility.

| Display control | Setting | Measured example at 5120 × 2160 |
| --- | --- | --- |
| Exploration FOV | 65° to 130° horizontal | A 65° camera reached 92° |
| Aiming FOV | 40° to 120° horizontal | A 40° camera reached 78° |
| ↶ Auto | Return that control to automatic aspect correction | Uses the viewport reported by the game |

**Stock FOV** is 65° in standard exploration and 40° when aiming, measured horizontally before correction. Turn **Ultrawide fix** off for the original camera. **↶ Auto** adjusts each angle for the viewport. At 5120 × 2160 the two automatic angles are about 80.7° and 51.8°.

Try **92° and 78°** for a wider view while aiming. These are example targets. A fresh installation uses automatic correction. The aiming angle cannot exceed the exploration angle. Press **Alt + Tab** while playing to adjust both sliders in the toolkit. **Live camera** displays the latest input and output angles. Settings are saved when you exit the game.

The targets correspond to two camera angles observed during gameplay. The game also uses other views, including a wider 75° camera. The toolkit interpolates zoom transitions and scales other angles. Scripted cameras, other weapons and cutscenes can differ. The built-in module uses DxWrapper during the session and leaves the original HUD layout in place. It runs without a second widescreen application.

**Flawless Widescreen** and its Deadpool module are included in the complete ZIP. The built-in camera runs independently. If the app is missing, **Dependencies → Download** opens the official ZIP. Extract it into the Flawless Widescreen directory and refresh. Its **Mods** controls let you switch FOV and experimental HUD correction independently and set the module’s fine adjustment from 0 to 200. Its neutral position is 100. Only the built-in camera uses degree targets. The first managed launch may ask for license acceptance and Windows elevation. The toolkit starts the portable helper minimized, selects Deadpool and closes its own instance when the game exits. A helper you started yourself stays open and keeps its settings. Close it before using the built-in camera. Turn off the HUD fix if interface elements disappear or drift.

## Graphics and startup

**Black screen during gameplay** — Set **Display → MSAA** to **Native**, save and relaunch. At 5120 × 2160 in Borderless mode, the toolkit resets 8× MSAA to Native, including when you load older settings. This keeps your resolution, FOV, texture filtering and FPS counter. Other MSAA levels remain experimental.

- **Match desktop** selects borderless mode, the desktop resolution and a cap of up to 60 FPS. **Game → Use native** clears graphics and widescreen overrides. Save or play to keep changes.
- **Display** offers 2× to 16× anisotropic filtering and experimental 2×, 4× or 8× MSAA. Choose **Native** to remove either override. **Mods** includes VSync, counter position, experimental Direct3D 9Ex and a choice of two DxWrapper versions.
- **Skip startup logos** checks the Activision, High Moon, Marvel and Mercenary videos before renaming them. Switch it off and save to restore the originals. Unknown files, incomplete sets and story cinematics stay untouched.
- The launcher requests dimensions through game arguments. In testing, a 3440 × 1440 request produced a 5120 × 2160 viewport. Check the in-game video menu if the dimensions differ. Custom modes and 5K2K remain experimental. High resolutions can affect textures and subtitles. Movies may keep their original aspect ratio.

## Frame pacing and mods

The recommended preset combines **-silent FPS=60** with a 60 FPS DxWrapper limit. Alternatives include Native, 30 and 57 FPS. Native removes the toolkit cap. The engine can still cap near 59 FPS. Higher rates can change gameplay speed. Keep other limiters off. If a scripted interaction stalls, try the native preset in **Game**. An existing d3d9.dll or d3d9.ini is preserved and blocks wrapper setup.

## Controller

Connect an Xbox-compatible XInput controller before Play. The Controller tab becomes available automatically. Move the sticks and triggers to inspect the live readings. Use the game’s own control layout for combat. The optional menu fallback maps the left stick to the pointer, A to click and B to Escape while the game is focused. Leave it off for native input. Avoid stacking remappers.

## Saves and recovery

**Saves** shows profile and checkpoint counts and the last checkpoint date. The toolkit keeps campaign data in **Saves/SaveData** and preferences in **Saves/Toolkit.json**. It migrates the old ! Portable Save directory and stops on conflicting files. Start through the toolkit to load your portable profile.

A temporary junction points Documents/My Games/Deadpool to Saves during play. An existing regular folder is set aside and restored on exit. Reopen the toolkit after an interruption before moving any folders. If Windows blocks the junction, check write access to the game and Documents locations.

**Back up** creates a dated snapshot under Backups. Play also creates a snapshot. **Restore** lets you select a snapshot, review its profile and checkpoint counts and restore it after creating a safety copy. Additional files are retained.

## Updates

Local checks work offline. **Updates → Check for updates** compares the toolkit, DxWrapper, Flawless Widescreen, the Deadpool module and the public Steam build for [app 224060](https://steamdb.info/app/224060/depots/). Local build IDs come from installation metadata. [SteamCMD.net](https://api.steamcmd.net/v1/info/224060) supplies the public ID. A match does not verify game files. Steam manages game downloads. Runtime checks are local and new upstream components may require testing.

The updater checks the exact Deadpool release ZIP against the GitHub SHA-256 digest. Since 1.2.0 the updater backs up the executable, Hub.dll and ToolkitUpdate.exe under LauncherUpdates for future updates. The previous 1.1 updater transfers only the interface and updater. On first launch the new interface restores missing camera and module components from its embedded bundle. Use the complete ZIP to update all runtime files and the startup executable. Existing customized files are preserved by the in-app update.

## Screenshots

### Display

![Display](docs/images/display.png)

### Mods

![Mods](docs/images/mods.png)

### Controller

![Controller](docs/images/controller.png)

### Saves

![Saves](docs/images/saves.png)

### Dependencies

![Dependencies](docs/images/dependencies.png)

### History

![History](docs/images/history.png)

### Game

![Game](docs/images/game.png)

### Updates

![Updates](docs/images/updates.png)

## Verification

A copied checkpoint rendered at 5120 × 2160 in Borderless mode after changing only forced 8× MSAA to Native. Automatic FOV, 16× filtering and the FPS counter stayed enabled. Launcher checks covered 80 display combinations and the two standard angles at 16:9 and 5120 × 2160. All eight tabs were captured with demonstration data.

The native camera was measured in a separate game session using a campaign checkpoint. The managed Flawless Widescreen test confirmed activation and automatic shutdown. Launcher checks covered repeated control changes, both live sliders, local settings, snapshot selection, logo reversal, component checks and all eight tabs. HUD placement across scenes, physical controller input, image quality and performance across graphics combinations remain unverified.

## Credits and sources

- **SkyforgerPT** / Toolkit design, WinUI 3 interface, portable saves and native camera implementation.
- **HaYDeN** / [Flawless Widescreen](https://www.flawlesswidescreen.org/) 1.0.15 and the Deadpool module, revision 1. The camera work uses the module as a reference. Original notices are in Flawless Widescreen/licences. Optional About music is omitted.
- **elishacloud and contributors** / [DxWrapper](https://github.com/elishacloud/dxwrapper) 1.10.8800.25 and 1.8.8600.25. See DxWrapper-LICENSE.txt.
- **cursey and contributors** / [SafetyHook 0.9.1](https://github.com/cursey/safetyhook/releases/tag/v0.9.1), [Zydis](https://github.com/zyantific/zydis) and [Zycore](https://github.com/zyantific/zycore-c). License texts are in Native.
- **Microsoft** / [DirectX](https://www.microsoft.com/en-us/download/details.aspx?id=35) and [Visual C++ 2010 SP1](https://www.microsoft.com/en-us/download/details.aspx?id=26999). Use x86 for the game and x64 for Flawless Widescreen.
- [PCGamingWiki](https://www.pcgamingwiki.com/wiki/Deadpool) · [WSGF](https://www.wsgf.org/dr/deadpool/en)

## Rebuild

Use a clean extracted release as the runtime base. Build-Toolkit.ps1 checks Support.sha256 and builds the application using PowerShell 7, .NET SDK 8.0.428, the 8.0.34 reference pack, the included Windows App SDK assemblies and the .NET Framework 4 compiler. To rebuild the optional x86 module first, run Native/Build-Fov.ps1 with **-SdkZip** pointing to the SafetyHook 0.9.1 amalgamated Zydis ZIP and **-CompilerBin** pointing to LLVM-MinGW 20261215. Keep game data and user settings outside the checkout.
