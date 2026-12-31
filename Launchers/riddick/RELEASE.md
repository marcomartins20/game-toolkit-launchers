# The Chronicles of Riddick Toolkit Launcher 1.2 — SkyforgerPT

Local build / [Setup and controls](README.md) / [Screenshots](#screenshots)

Manage both campaigns, portable profiles under `Saves`, ultrawide settings, graphics, Skip studio logos and controller fallback.

## Changes

- Added **Vulkan / OpenGL present method** in **Display → NVIDIA Game Profile**. Enable **Unlock risky settings** to select Driver default, Auto, Prefer native or Layered DXGI. Resolution changes preserve this choice. Pending edits show the saved value.
- Added a **General preset** that keeps the selected resolution, uses the supported desktop refresh rate and matches the NVIDIA game limit to it. Presentation and threading return to Driver default. Textures stay at Highest and character shadows stay on. VSync, AA, ambient occlusion, motion blur and depth of field are off.
- Added warnings for audio dropouts, frame pacing, mouse latency, cropping, aspect ratio and borderless windows. **Unlock risky settings** enables advanced edits until Save or Play.
- Added a separate **Fullscreen resolution** selector and a last window check. Exit before changing modes. Borderless remains experimental and can leave a 59 px gap at 5K2K.
- NVIDIA game profile changes wait for Save or Play. Use **Off / no cap** to disable the game cap. **Driver default** inherits global settings. Portable snapshots exclude the driver profile.
- Paused repeated interface draws while the game runs and skipped in-game device scans when controller fallback is off.

## Installation and testing

Close the game and launcher. Keep the existing interface, saves, configuration and game files beside **Riddick Toolkit Launcher.exe**. See the [display guide](README.md#display-and-performance) before changing settings.

Launcher checks covered all four resolutions at 165 Hz with a 165 FPS limit and simulated lower desktop rates. Earlier play tests covered fullscreen size at all four resolutions. Stutters remained at 5K2K. The new interface and temporary locks were checked separately. All four presentation choices were verified in an unsaved driver session. The background workload change was tested with a simulated game exit and still needs gameplay measurements.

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
