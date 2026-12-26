# Need for Speed Most Wanted (2005) • Black Edition Toolkit Launcher

**SkyforgerPT / 1.1.0 / Windows 11 x64**

[Download the portable ZIP](https://github.com/marcomartins20/nfsmw-toolkit-launcher/releases/download/v1.1.0/NFSMW-Toolkit-Launcher-1.1.0.zip) · [Release notes](https://github.com/marcomartins20/nfsmw-toolkit-launcher/releases/tag/v1.1.0) · [Screenshots](#screenshots)

Tune widescreen gameplay, skip the intro, adjust HD reflections and back up your progress in one portable launcher. Mod Finder checks selected authors' release feeds and lets you compare packages before installing them.

![Overview](docs/page0.png)

## Installation

1. Close the game and extract the ZIP beside **speed.exe**. Keep **LauncherUI** intact. Use a writable game folder.
2. Run **NFSMW Toolkit Launcher.exe**. Check **Dependencies** and make a backup in **Saves**.
3. Choose Balanced or Quality. Review changes in Overview and select Save or Play.

Designed for an **existing portable installation** with Ultimate ASI Loader x86 and the classic [Widescreen Fix](https://github.com/ThirteenAG/WidescreenFixesPack/releases/tag/nfsmw). Play requires `CustomUserFilesDirectoryInGameDir = Saves` (or the legacy `! Portable Save`), `WriteSettingsToFile = 1` and an existing `NFS Most Wanted/Settings.ini` in that directory. This is not a converter for a stock installation. The game, profiles and third-party mods are not included. The banner reads local artwork or your own `LauncherUI/cover.jpg`.

## What's new in 1.1.0

- **Move to Saves** on Overview or Saves backs up the old folder, moves it to `Saves`, verifies every file and updates Widescreen Fix. If both directories exist the operation stops without merging. Restoring an older snapshot keeps the current save path.
- **Check Updates** is available on every screen. Release checks refresh at startup after six hours. No updates are installed in the background.
- **Green** means Installed or Updated. **Yellow** shows a newer release and the version change. The menu badge counts available updates. **Red** flags blocked releases or failed checks. **Grey** marks disabled or missing components.
- Importing a disabled plugin enables it with a rollback snapshot. Known builds without version metadata are recognized by SHA-256, including HUD Adapter 1.0.0.800. **Loaded last run** means Windows reported the plugin in the game process. This does not guarantee every visual effect is working.

## Graphics, audio and input

- **Display** uses native desktop resolution in borderless fullscreen. Adjust simulation timing, VSync, video framing, high quality audio and Skip Intro. Keep story videos intact.
- **Graphics and Reflections** expose shadow resolution, shadow detail, particle effects, filtering, motion blur, road and vehicle reflections, and original visual treatment. Balanced uses 2048 shadows. Quality selects 4096 and 1.5× vehicle reflections where supported.
- **Camera & HUD** includes Hor+ scaling, menu size, HUD constraints, mouse sensitivity and camera return timing.
- **Controller** supports Xbox and PlayStation prompts, dynamic switching and deadzones. Use one gamepad handler. Let Xtended Input handle prompts when it is installed.

## Mod Finder and updates

![Mod Finder](docs/page8.png)

Search by name, author or feature. **Check Updates** queries GitHub and includes matching release notes. The catalog is curated. There are no car packs. Select **Install** or **Update** directly in Mod Finder or Updates. Verified packages download and install in one click with a rollback snapshot. The launcher checks GitHub's SHA-256 digest or a catalog hash for known packages. Local archives, builds without a verified digest and certain compatibility-sensitive fixes still require review. Existing INIs are preserved except for migration of legacy Xtended Input bindings and settings. The 12 September 2026 Widescreen Fix is on hold after a startup crash. Keep a working build such as 23 April 2026. A short in-memory cache and public release fallback reduce API traffic.

| Component | Support |
| --- | --- |
| [ASI Loader](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases), [Widescreen Fix](https://github.com/ThirteenAG/WidescreenFixesPack/releases/tag/nfsmw) | Core packages. Keep portable settings intact. |
| [Xtended Input](https://github.com/xan1242/NFS-XtendedInput/releases), [Extra Options](https://github.com/ExOptsTeam/NFSMWExOpts/releases) | Windows 11 MW input pack and Black Edition settings |
| [HD Reflections](https://nfsmods.xyz/mod/3363), [HD Content Support](https://nfsmods.xyz/mod/2151), [HUD Adapter](https://nfsmods.xyz/mod/638) | Author downloads and compatible ZIP imports |
| [MWFixes](https://github.com/GrimMaple/mwfixes), [MWCrashFix](https://github.com/x0reaxeax/MWCrashFix) | Check supported executable and overlapping R6025 fixes first. |
| [Mets' Custom Menus and Camera Settings](https://github.com/Mets3D/mets_nfsmw_mods) | Optional 1.3 plugins. Install Custom Menus before Camera Settings. |

Author guides also cover HD fonts, original vinyl textures and cutscene troubleshooting. Fusion Fix preview is an alternative setup. Do not stack it with classic Widescreen Fix. Fusion Rain Droplets requires a compatible Fusion Fix installation.

**Updates** checks the toolkit release feed and mod sources. A launcher update replaces the UI and updater only. For a full runtime or source refresh, extract the complete ZIP again.

## Recovery

Profiles and backups remain local. The launcher creates snapshots before Play and before writing managed files. Restore from **Saves** with the game closed. Only restore trusted backups. Keep `LauncherData/Backups` private.

## Screenshots

[Display](docs/page1.png) · [Graphics](docs/page2.png) · [Reflections](docs/page3.png) · [Camera & HUD](docs/page4.png) · [Controller](docs/page5.png) · [Gameplay](docs/page6.png) · [Mods](docs/page7.png) · [Dependencies](docs/page10.png) · [Updates](docs/page11.png)

## Build

Use the LauncherUI runtime folder from the release alongside this source tree. Run Build-Toolkit.ps1 with PowerShell 7, .NET SDK 8.0.428, the 8.0.34 reference pack and the Windows .NET Framework compiler. Adjust the SDK paths if needed. The build reuses the WinUI runtime in the ZIP.

ZIP SHA-256 `82FC866D25114DD934926B477837BB0BA41A77753EC528FC958476389B3BEA37`
