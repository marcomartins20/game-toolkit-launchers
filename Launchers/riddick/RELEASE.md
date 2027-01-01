# The Chronicles of Riddick Toolkit Launcher 1.2.2 — SkyforgerPT

[Setup and controls](README.md) · [Display guide](README.md#display-and-performance) · [Screenshots](#screenshots)

Play **Escape from Butcher Bay** and **Assault on Dark Athena** from the 2009 collection. Choose a fullscreen resolution and apply a general preset that adapts to your display. Both campaigns keep their profiles and progress in the portable `Saves` folder.

**New in 1.2.2** — The shared skull icon now appears on the launcher executable, in the title bar and on the Windows taskbar. The sidebar keeps Riddick’s artwork and amber accents. Both campaigns use the same launcher. The icon is embedded so upgrades from 1.2.1 work without copying extra files. Saves and game settings stay in place.

**Upgrading from before 1.2.1** — The launcher keeps `Environment.cfg` under `RiddickData/Config`. Leave `! Portable Config` in place until the first launch. The launcher backs up your settings, moves them and removes the old folder when empty. If both locations already contain settings, it stops so you can compare them safely. [Portable data and recovery](README.md#portable-data)

**Getting started** — Close the game and launcher, back up your settings and extract the complete ZIP beside the game's `System` folder. Keep `LauncherUI` together with **Riddick Toolkit Launcher.exe**. The game is required and sold separately.

**Upgrading in the launcher from 1.1** — After the first restart, open **Updates → Check for updates → Finish update** to install the new executable. The full ZIP does both steps in one go.

## Display and update features introduced in 1.2

- **Display** lists every resolution Windows reports for the primary display once. **Tested** marks 3440 × 1440 and 5120 × 2160 when available. Choose your resolution before starting the game.
- **General preset** keeps that resolution and selects a supported refresh rate. On NVIDIA, the game’s FPS cap follows that rate. Threaded optimization and Vulkan / OpenGL presentation use the driver defaults.
- **Graphics** keeps high texture quality, filtering and character shadows. The preset turns off VSync, anti-aliasing, ambient occlusion, motion blur and depth of field. **Unlock risky settings** lets you change advanced options until Save or Play.
- **NVIDIA game profile** adds a presentation selector. Changes apply on Save or Play and stay outside portable backups. The launcher pauses repeated interface updates during gameplay.
- **Updates** now backs up and replaces the game-specific executable together with the interface and updater.

## Graphics and optional fixes

Adjust anisotropic filtering and choose anti-aliasing or ambient occlusion. Try the reversible **Skip studio logos** option on compatible installations. Controller fallback uses [SDL](https://github.com/libsdl-org/SDL/releases/tag/release-3.4.22). The optional [CUbe UW by mvico](https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/7) requires a separate download.

## Known issues and testing

**Fullscreen is recommended.** Exit the game before changing resolution or aspect ratio. In-game changes can shift or stretch the image. Experimental borderless mode left a 59 px gap at 5K2K. Some stutter remained in play tests. If the audio breaks up, try a 60 FPS cap while keeping your usual refresh rate. VSync at 60 Hz can add mouse delay.

Launcher checks covered all 27 sizes reported on the reference display and simulated other mode lists. Earlier play tests covered fullscreen size at 1920 × 1080, 3440 × 1440, 3840 × 2160 and 5120 × 2160. The new interface and temporary locks were checked separately. All four presentation choices were verified in an unsaved driver session. The background workload change was tested with a simulated game exit and still needs gameplay measurements.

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
