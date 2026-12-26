# Black & White 2 Toolkit Launcher by SkyforgerPT

**[Download 1.1](https://github.com/marcomartins20/black-white-2-toolkit-launcher/releases/download/v1.1.0/BW2-Toolkit-Launcher-1.1.zip)** · Windows 11 x64 · [Release notes](https://github.com/marcomartins20/black-white-2-toolkit-launcher/releases/tag/v1.1.0) · [Controller layout](#controller-layout) · [Screenshots](#screenshots)  
Launch Black & White 2 and Battle of the Gods from one window. Both campaigns use local saves, a shared display configuration and separate compatibility switches.

## Graphics and startup

**Display & interface** adds 2× to 16× anisotropic filtering and experimental 2×, 4× or 8× MSAA through DxWrapper. Select Native to remove an override. BlackFixer handles HUD and text scaling separately.

**Components → Skip intro** temporarily hides the recognized EA logo for the selected campaign. The toolkit restores it on exit or at the next start after an interruption. This covers both Black & White 2 and Battle of the Gods.

The launcher was checked with a demo profile. In-game image quality, performance and startup timing still need confirmation.

## Installation

1. Use a writable copy of the game with the [1.42 unofficial patch](https://www.bwgame.net/downloads/black-white-2-unofficial-patch-v1-42.1421/) and the [Battle of the Gods 1.1 fan patch](https://www.bwgame.net/downloads/bw2-botg-v1-1-fan-patch.1422/). Both campaigns are required. The toolkit checks the exact builds listed below.
2. Close the games and launcher. Extract the complete release ZIP beside `white.exe`. Keep `BW2 Toolkit Launcher.exe` and the entire `LauncherUI` folder together. On upgrade replace only those two items. Keep `Saves` and `LauncherData`.
3. Run **BW2 Toolkit Launcher.exe**. Open **Dependencies** to check the x86 libraries. Follow the vendor links for any missing requirements and press **Refresh**.
4. For HUD and text scaling, go to **Components → Download**. Save [BlackFixer 2.0.0 by zoli456](https://community.pcgamingwiki.com/files/file/3983-black-white-2-fixer/) as `BlackFixer.7z` beside the launcher or in Downloads. Choose **Import**, then **Refresh**. The importer verifies the archive and copies only the ASI and INI for each campaign. Enable DxWrapper and BlackFixer for both. Existing working installations can skip this step.
5. Choose the internal resolution, display mode, VSync and frame rate in **Display & interface**. Select **Save**, choose a campaign and press **Play**. Keep the launcher open until the session ends.

## Controller layout

The game uses a mouse and keyboard. The launcher can translate an XInput or Windows Gaming Input gamepad into mouse actions for either campaign.

1. Connect an Xbox-compatible XInput controller. Disable duplicate mouse mappings in Steam Input or other remappers.
2. Open **Controller** and enable **XInput mouse control** before pressing **Play**. The guide stays visible when disconnected. You can switch it on even before connecting. The launcher waits for a controller and reconnects automatically. Press A or move the left stick on this page to test input. If Windows only detects the Xbox Wireless Adapter, pair the controller or use a USB data cable.
3. Keep the launcher running and the game window focused. Keep a keyboard and mouse handy for shortcuts, text entry and precise gestures.

| Control | Action |
| --- | --- |
| Left stick | Move the hand |
| A | Left click. Hold and move the stick to drag |
| B | Right click. Hold and move the stick to drag |
| LB / RB | Tap to zoom out / in |

## Saves and updates

**Profiles & backups** opens the local `Saves` folder and lets you create and restore snapshots. Restoring creates a safety copy first. During play the toolkit temporarily links the game folders under Documents to local saves or synchronizes a session copy. Existing unrelated Documents folders are protected. If a session is interrupted, reopen the launcher in the same location before moving it.

**Dependencies** and **Updates** show the detected local version, installation source and status. An inactive **Installed** button means no install is needed. A missing component offers a download. **Not checked** refers to the online version only. Mixed installations show the lowest detected version.

**Updates → Check for updates** checks stable releases in this repository, BlackFixer, DxWrapper, the game patches and Visual C++ x86. DirectX and OpenAL checks use local files. Launcher updates require a matching GitHub SHA-256 digest. Other downloads open their publisher pages. A newer mod may need compatibility testing.

## Supported builds

| Relative path | SHA-256 |
| --- | --- |
| `white.exe` | `CA745211AC9C63C439493FF14FA27507C4B99D199AF4FD2B48577BCCFD851DB2` |
| `Black & White 2 Battle of the Gods\BattleOfTheGods.exe` | `0B6C9509A68A515BD7891D56304EEDD8283B1C8B7FF706A9393B3CADC76567A5` |

The portable ZIP contains the launcher, .NET 8 and Windows App SDK runtime files, and [DxWrapper 1.6.8300.25 by Elisha Riedlinger](https://github.com/elishacloud/dxwrapper) with configuration for each campaign. See the license files under `LauncherUI`. Supply your own game, expansion, patches and optional BlackFixer archive.

Testing covers the interface, navigation, sliders and component switches. Physical controller input, full campaign playthroughs, live self-update installation and every ultrawide resolution remain unverified.

## Rebuilding the launcher

Use Windows x64, .NET SDK 8.0.428, reference pack 8.0.34 and the .NET Framework 4 compiler. This is a rebuild against the portable runtime. Extract the release's `LauncherUI` directory into the checkout for the WinUI references and app host. Extract the verified BlackFixer 2.0.0 archive into `Fix2` so both campaign directories are directly beneath it. Only the six DxWrapper files matching `mods.txt` are embedded.

Run `.\build-public.ps1` then `.\package.ps1` from the checkout in PowerShell. Move the downloaded ZIP elsewhere first. The package script expects a clean runtime folder. Keep the included licenses and notices.

## Screenshots

### Display & interface

![Display & interface](media/0.png)

### Campaigns

![Campaigns](media/1.png)

### Components

![Components](media/2.png)

### Profiles & backups

![Profiles & backups](media/3.png)

### Controller

![Controller](media/4.png)

### Dependencies

![Dependencies](media/5.png)

### Updates

![Updates](media/6.png)

### Mod history

![Mod history](media/7.png)
