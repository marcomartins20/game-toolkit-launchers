# Psi-Ops: The Mindgate Conspiracy Toolkit Launcher

**SkyforgerPT / 1.1 / Windows 11 x64**

[Download the portable ZIP](https://github.com/marcomartins20/psi-ops-toolkit-launcher/releases/download/v1.1.0/PsiOps-Toolkit-Launcher-1.1.zip) · [Release notes](https://github.com/marcomartins20/psi-ops-toolkit-launcher/releases/tag/v1.1.0) · [Controller layout](#controller) · [All ten screens](#screenshots)

Set up widescreen play, tune the camera and keep campaign progress with your game. The launcher includes the widescreen patch, ASI loader and a Direct3D compatibility option. You need your own Windows copy of Psi-Ops.

## Graphics and startup

**Graphics** combines ultrawide HUD width and inventory edge correction with up to 16× anisotropic filtering, 2× to 8× MSAA and optional 2× supersampling per axis through dgVoodoo. Supersampling draws four times as many pixels. Start with native resolution if performance drops.

**Mods → Skip intro** temporarily skips verified startup logos and restores them on exit or recovery. Story cinematics stay available.

## Installation

1. Close the game. Extract the complete release ZIP beside `PsiOps.exe` in a writable folder on an NTFS drive. Keep the **LauncherUI** and **Components** folders intact.
2. Run **PsiOps Toolkit Launcher.exe**. Open **Dependencies** to check local files. Keep only one widescreen solution active. Resolve Fusion Fix preview or Xidi conflicts before saving.
3. Choose your display mode and press **Save** or **Play** to apply the selected fixes. Start at **60 FPS**. Higher limits can affect jumping and ladders.

### Portable progress

The toolkit moves a single legacy `save` folder into `Saves` and uses a temporary directory junction while the game runs. If both folders contain progress, preserve both and resolve conflicts before playing. Always start through the toolkit. Reopen it after an interrupted session for recovery.

Use **Saves** to create or restore snapshots. Keep `Saves`, `Backups` and `GameConfig.ini` when moving the game. Launcher preferences travel in `Saves/Toolkit.json`.

## Graphics

- **HUD width** moves health and ammunition towards the edges without stretching the reticle. The default uses 85% of the extra width. Keep **Display → HUD correction** on.
- **Inventory edge fix** keeps inactive pickup icons off screen. This removes the white rectangle seen on the right at 3440 × 1440.
- **Texture filtering**, **anti-aliasing** and **supersampling** require a recognized local dgVoodoo 2 installation. The tested profile uses 16× anisotropic filtering, 4× MSAA and experimental 2× scaling on each axis. Return to Native if performance drops or effects break.
- **Mods → Skip intro** skips recognized startup videos by default. Story movies remain available.

Play temporarily adjusts matching HUD data in up to 13 levels and sets aside recognized startup videos. Quit normally and let the toolkit restore the original files. After an interruption, reopen the launcher before moving or modifying the game. Keep any recovery files until that step completes. Unknown HUD layouts and movie hashes are skipped.

## Display

Select a mode reported by Windows or enter custom dimensions. The widescreen patch controls resolution, HUD correction and FOV scaling. The original game menu can still show a legacy resolution. Try 100% FOV first. Treat 5120 × 2160 as experimental.

The toolkit recognizes dgVoodoo 2.8.0.1 for borderless play and frame limits. With no existing D3D9 proxy it can stage DxWrapper for the session. For an unfamiliar proxy, use fullscreen and the native frame rate. Keep a single active wrapper.

## Controller

Connect an Xbox-compatible XInput pad. The Controller page becomes available when detected. Enable the fallback for keyboard and mouse controls, or leave it off with Steam Input or another mapper. The first detected pad drives the fallback. Check your in-game bindings if you changed the defaults.

| Input | Action |
| --- | --- |
| Left stick / right stick | Move / aim |
| RT / LT | Fire / telekinesis |
| Hold LT + D-pad up or down | Raise or lower the target |
| A / B / X / Y | Jump or interact / wall / melee / lock |
| LB / RB | Mind drain / switch weapon |
| Stick clicks | Crouch / sniper |
| D-pad up / down / left / right | Pyrokinesis / mind control / remote view / aura |
| Menu / View | Escape / inventory |

## Updates

Open **Updates** for local installation status. **Check for updates** queries GitHub for the launcher and supported components. A newer upstream build may still need game testing. Presence-only checks cannot establish the latest version. Offline play remains available.

The updater checks the release asset SHA-256 and keeps rollback copies for the launcher logic and updater. For host or runtime changes, extract the full ZIP with the launcher closed.

## Components and credits

Toolkit and WinUI 3 interface by **SkyforgerPT**. The ZIP includes third-party notices and runtime files. No game executable, game data or personal profiles are included.

- ThirteenAG · [Psi-Ops Widescreen Fix, 21 May 2026](https://github.com/ThirteenAG/WidescreenFixesPack/tree/105368113c38728e63970e4ce93ce1207b4c0d08) and [Ultimate ASI Loader 9.7.1](https://github.com/ThirteenAG/Ultimate-ASI-Loader/releases/tag/v9.7.1)
- elishacloud · [DxWrapper](https://github.com/elishacloud/dxwrapper) 1.8.8600.25
- Optional separate installations · [dgVoodoo2 by Dege](https://dege.freeweb.hu/dgVoodoo2/dgVoodoo2/) and [DSOAL by kcat](https://github.com/kcat/dsoal) with [OpenAL Soft](https://github.com/kcat/openal-soft)

### Build and verification

Run `Build-Toolkit.ps1` from the extracted package with the .NET 8.0.428 SDK, 8.0.34 reference pack and .NET Framework compiler available. The source checkout needs the release runtime folders.

Isolated checks covered 3440 × 1440 configuration, repeated switches and selections, slider synchronization, window settings, reversible widescreen and audio changes, save migration and snapshot restore. The 1.1 build was also tested in Solitary Confinement at 3440 × 1440 with borderless output. The inventory rectangle disappeared and the health and weapon groups moved outwards. The intro switch was tested on Windows. Physical gamepad play, campaign completion, frame pacing, 5K2K output and a live upgrade remain unverified.

## Screenshots

### Display

![Display](docs/images/display.png)

### Gameplay

![Gameplay](docs/images/gameplay.png)

### Controller

![Controller](docs/images/controller.png)

### Audio

![Audio](docs/images/audio.png)

### Graphics

![Graphics](docs/images/graphics.png)

### Mods

![Mods](docs/images/mods.png)

### Saves

![Saves](docs/images/saves.png)

### Dependencies

![Dependencies](docs/images/dependencies.png)

### History

![History](docs/images/history.png)

### Updates

![Updates](docs/images/updates.png)
