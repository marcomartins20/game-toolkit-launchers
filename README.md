# Need for Speed Most Wanted (2005) • Black Edition Toolkit Launcher

**SkyforgerPT / 1.0.2 / Windows 11 x64**

[Download the portable ZIP](https://github.com/marcomartins20/nfsmw-toolkit-launcher/releases/download/v1.0.2/NFSMW-Toolkit-Launcher-1.0.2.zip) · [Release notes](https://github.com/marcomartins20/nfsmw-toolkit-launcher/releases/tag/v1.0.2) · [Screenshots](#screenshots)

Tune widescreen gameplay, skip the intro, adjust HD reflections and back up your progress in one portable launcher. Mod Finder checks selected authors' release feeds and lets you compare packages before installing them.

![Overview](docs/page0.png)

## Installation

1. Close the game and extract the ZIP beside **speed.exe**. Keep **LauncherUI** intact. Use a writable game folder.
2. Run **NFSMW Toolkit Launcher.exe**. Check **Dependencies** and make a backup in **Saves**.
3. Choose Balanced or Quality. Review changes in Overview and select Save or Play.

Designed for an **existing portable installation** with Ultimate ASI Loader x86 and the classic [Widescreen Fix](https://github.com/ThirteenAG/WidescreenFixesPack/releases/tag/nfsmw). Play requires `CustomUserFilesDirectoryInGameDir = ! Portable Save`, `WriteSettingsToFile = 1` and an existing `! Portable Save/NFS Most Wanted/Settings.ini`. This is not a converter for a stock installation. The game, profiles and third-party mods are not included. The banner reads local artwork or your own `LauncherUI/cover.jpg`.

## Graphics, audio and input

- **Display** uses native desktop resolution in borderless fullscreen. Adjust simulation timing, VSync, video framing, high quality audio and Skip Intro. Keep story videos intact.
- **Graphics and Reflections** expose shadow resolution, shadow detail, particle effects, filtering, motion blur, road and vehicle reflections, and original visual treatment. Balanced uses 2048 shadows. Quality selects 4096 and 1.5× vehicle reflections where supported.
- **Camera & HUD** includes Hor+ scaling, menu size, HUD constraints, mouse sensitivity and camera return timing.
- **Controller** supports Xbox and PlayStation prompts, dynamic switching and deadzones. Use one gamepad handler. Let Xtended Input handle prompts when it is installed.

## Mod Finder and updates

![Mod Finder](docs/page8.png)

Search by name, author or feature. **Search online** queries GitHub and includes matching release notes. The catalog is curated. There are no car packs. **Compare** downloads a candidate and checks the files against your installation. **Install** and **Replace** require confirmation. Packages with published SHA-256 digests are checked. Verify the source yourself when an older release has no digest. Existing INIs are preserved, so review any new options after upgrading.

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

ZIP SHA-256 `0F74B80CF0B07D927B85F48426BC27CDBBF1551AC7D4ED82DB451988CC16ACBB`
