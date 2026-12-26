# Deadpool Toolkit Launcher 1.1

**by SkyforgerPT** · Windows 11 x64 · [Download the Windows ZIP](https://github.com/marcomartins20/deadpool-toolkit-launcher/releases/download/v1.1.0/Deadpool-Toolkit-Launcher-1.1.zip) · [Release notes](https://github.com/marcomartins20/deadpool-toolkit-launcher/releases/tag/v1.1.0) · [Screenshots](#screenshots)

Keep your campaign beside the game, choose a frame limit, set up ultrawide correction and launch Deadpool from a single window.

| Display | Compatibility | Progress |
| --- | --- | --- |
| Display modes, custom resolution and borderless play | DxWrapper, optional HUD and FOV correction, Xbox detection | Local Saves, automatic snapshots and recovery |

## Graphics and startup

**Display** adds 2× to 16× anisotropic filtering and experimental 2×, 4× or 8× MSAA. The included DxWrapper applies these choices during play. Choose Native to remove either override. Flawless Widescreen handles ultrawide HUD and field of view separately.

**Mods → Skip startup logos** checks the Activision, High Moon, Marvel and Mercenary videos before changing them. Switch it off and save to restore the original names. Custom or incomplete sets stay untouched.

The launcher was checked with a demo profile. In-game image quality, performance and startup timing still need confirmation.

## Installation

1. Extract the **complete ZIP** into the game directory. Keep **Deadpool Toolkit Launcher.exe**, LauncherUI, Components and Flawless Widescreen beside Binaries and TransGame.
2. Start **Deadpool Toolkit Launcher.exe**. Open **Dependencies** to check the 32-bit game libraries. Follow the Microsoft setup prompts if needed and press **Refresh**.
3. Choose a resolution and window mode under **Display**. **Save** records your choices. **Play** saves and starts the game. Keep the launcher open until the game exits.

Requires a separately installed copy of the game with Binaries/DP.exe. No game files, personal profiles or checkpoints are included. Keep the original game language resources. The launcher UI is in English.

## Ultrawide

The release includes **Flawless Widescreen 1.0.15 x64** by HaYDeN. Its Deadpool module comes from the official plugin catalog on first setup.

1. Choose **Mods → Deadpool / HUD and FOV → Set up**. Windows may request elevation for Flawless Widescreen. Review its license and use selective plugin installation.
2. Under **Available Plugins → FWS Plugins**, select **Deadpool**. Enable the fix and the HUD and FOV options offered by the module. Leave Flawless Widescreen running.
3. Press **Refresh**, choose a wide resolution such as **3440 × 1440** and enable **Automatic ultrawide fix**. Play checks for the module when a wide preset is selected. Game default leaves resolution control to the game.

The launcher requests dimensions through launch arguments. If the game overrides them, select the same resolution in its video menu. Custom modes and 5120 × 2160 are experimental. High resolutions can affect textures and subtitle size. Movies may keep their original aspect ratio. The launcher leaves Coalesced.ini untouched.

## Frame pacing and mods

The recommended preset combines **-silent FPS=60** with a 60 FPS DxWrapper limit. Alternatives include Native, 30 and 57 FPS. Keep other limiters off. If an interaction stalls, try Native. Disable borderless and the counter as well to bypass the wrapper entirely. An unrelated d3d9.dll or d3d9.ini is preserved and blocks wrapper setup.

**Skip startup logos** renames the four recognized studio movies reversibly. Incomplete or ambiguous sets disable this switch. Story cinematics stay untouched.

## Controller

Connect an Xbox-compatible XInput controller before Play. The Controller tab becomes available automatically. Move the sticks and triggers to inspect the live readings. Use the game's own control layout for combat. If a menu is difficult to navigate, the optional fallback maps the left stick to the pointer, A to click and B to Escape while the game is focused. Leave it off for native input. Avoid stacking remappers.

## Saves and recovery

The launcher migrates the old ! Portable Save directory into **Saves**, preserving SaveData. Conflicting files stop migration. A temporary junction points Documents/My Games/Deadpool to Saves while the game is running. An existing regular folder is set aside and restored on exit. Reopen the toolkit after an interruption before moving any folders.

**Saves → Back up** creates a snapshot under Backups. Play also creates a snapshot. Restore copies the latest snapshot after creating a safety copy and retains additional files. Review backups periodically. Toolkit preferences are stored in Saves/Toolkit.json.

## Updates

Local checks keep working offline. **Updates → Check for updates** queries GitHub and the Flawless Widescreen site. The plugin and legacy runtimes use local detection. Use the official plugin manager for module updates. New upstream components may need compatibility testing.

The updater checks the release ZIP against the GitHub SHA-256 digest and replaces Hub.dll and ToolkitUpdate.exe with a recovery copy under LauncherUpdates. Download a full release for host, runtime or bundled component changes.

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

### Updates

![Updates](docs/images/updates.png)

## Verification

Tested launcher startup, game process launch, session cleanup, local save migration and display navigation on Windows. Repeated switches and selections retained their controls. Slider synchronization and snapshot restoration were tested with a demonstration profile. Full campaign progression, physical controller input, measured frame timing, ultrawide rendering and installation of a future self-update remain unverified.

## Credits and sources

- **SkyforgerPT** / Toolkit design, WinUI 3 interface, portable saves and integration.
- **elishacloud and contributors** / [DxWrapper](https://github.com/elishacloud/dxwrapper) 1.8.8600.25. See DxWrapper-LICENSE.txt.
- **HaYDeN** / [Flawless Widescreen](https://www.flawlesswidescreen.org/) and Deadpool module. The portable application includes its original licenses under Flawless Widescreen/licences. Optional About music is omitted.
- **Microsoft** / [DirectX](https://www.microsoft.com/en-us/download/details.aspx?id=35) and [Visual C++ 2010 SP1](https://www.microsoft.com/en-us/download/details.aspx?id=26999). Use x86 for the game and x64 for Flawless Widescreen.
- [PCGamingWiki](https://www.pcgamingwiki.com/wiki/Deadpool) · [WSGF](https://www.wsgf.org/dr/deadpool/en)

## Rebuild

Use the extracted release as the runtime base. Build-Toolkit.ps1 uses .NET SDK 8.0.428, the 8.0.34 reference pack, the included Windows App SDK assemblies and the .NET Framework 4 compiler. Run it from PowerShell with the launcher closed. Keep game data and user settings outside the source checkout.