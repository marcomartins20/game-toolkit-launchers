﻿# Pariah Launcher

**SkyforgerPT** · Windows PC · Pariah 1.03 · **1.2**

[Download the Windows ZIP](https://github.com/marcomartins20/pariah-launcher/releases/download/v1.2.0/Pariah-Launcher-1.2-EN.zip) · [Release notes](https://github.com/marcomartins20/pariah-launcher/releases/tag/v1.2.0) · [Installation](#installation) · [Settings](#all-settings) · [Controller layout](#controller-layout)

Play the campaign with **portable local saves**, the built-in ultrawide fix, per-weapon adjustments and controller support. The launcher includes SDL and an optional dgVoodoo wrapper with a frame limiter.

> **Test coverage** — 3440 × 1440 is the only ultrawide resolution tested in gameplay. All other ultrawide modes, including 5120 × 2160 (5K2K), remain untested in game. Some fonts may still appear too large or too small. The earlier campaign test used an Xbox Elite Series 2.

[![Pariah campaign at 3440 × 1440](media/v6-defence.jpg)](media/v6-defence.jpg)

[View all 10 launcher tabs](#screenshots)

## Windows 11 interface

**WinUI 3 · 1.2 · SkyforgerPT**  
[Download Pariah-Launcher-1.2-EN.zip](https://github.com/marcomartins20/pariah-launcher/releases/download/v1.2.0/Pariah-Launcher-1.2-EN.zip) · [Release notes](https://github.com/marcomartins20/pariah-launcher/releases/tag/v1.2.0)

Extract the **entire ZIP** into the game directory. Keep **Pariah Launcher.exe** and **LauncherUI** together. The x64 UI includes its .NET and Windows App SDK runtimes. The game settings engine uses .NET Framework 4.8. If the UI folder is missing, the previous settings window opens for recovery.

Open **Dependencies** before the first launch. **Refresh** checks again. For a missing Microsoft runtime, use **Download**, then **Install…** and select the signed setup file. Complete the publisher's prompts. File detection checks presence and does not guarantee a working driver.

Use **Dependencies** to check SDL, dgVoodoo 2 and Creative ALchemy. Open **dgVoodoo 2** to install the included wrapper for borderless mode. **Audio** provides the official Creative download and installer check. Campaign progress stays in `Saves/SavedGame`.

The resolution menu includes modes reported by the primary display alongside common ultrawide and 5K2K presets. Use the SDL fallback only when native controls need it. The interface follows the Windows animation setting. Mica depends on Windows transparency settings.

**Local saves** live under `Saves` beside the launcher. Keep engine-created temporary folders with the game. Finish any interrupted game session with your previous launcher before upgrading.

## Installation

1. Use a writable **Pariah 1.03** folder on 64-bit Windows with .NET Framework 4.8. The [game update](https://community.pcgamingwiki.com/files/file/551-pariah-v103-patch/) is separate. The Russian 1.078 edition is incompatible. Start the game once, create a profile and exit.
2. Place the unsigned **Pariah Launcher.exe** beside the **System** folder. It detects the game there. 
3. For a fresh installation, select **dgVoodoo 2 → Install dgVoodoo 2.87.8** if you want scaling, borderless mode or an FPS limit. The launcher protects existing wrappers.
4. To apply the full fix, choose **Profiles & backups → Apply ultrawide preset**, then confirm the resolution under **Display & camera**. Skip the preset to keep your current tuning. The preset targets 3440 × 1440. Other aspects may need manual FOV and HUD adjustments.
5. Connect a gamepad to unlock **Controller**, select its slot and enable **Controller fix**. Click **Play**, review the changes and keep the launcher open for gamepad input. Reload after playing.

## Screenshots

Select a screenshot to open it at full size. Controller availability depends on the connected device.

| Display & camera | Graphics |
| --- | --- |
| [![Pariah Launcher — Display & camera](media/Display.png)](media/Display.png) | [![Pariah Launcher — Graphics](media/Graphics.png)](media/Graphics.png) |

| Weapons | HUD & text |
| --- | --- |
| [![Pariah Launcher — Weapons](media/Weapons.png)](media/Weapons.png) | [![Pariah Launcher — HUD & text](media/HUD.png)](media/HUD.png) |

| Audio | Mouse & input |
| --- | --- |
| [![Pariah Launcher — Audio](media/Audio.png)](media/Audio.png) | [![Pariah Launcher — Mouse & input](media/Mouse.png)](media/Mouse.png) |

| dgVoodoo 2 | Profiles & backups |
| --- | --- |
| [![Pariah Launcher — dgVoodoo 2](media/Wrapper.png)](media/Wrapper.png) | [![Pariah Launcher — Profiles & backups](media/Profiles.png)](media/Profiles.png) |

| Controller | Dependencies |
| --- | --- |
| [![Pariah Launcher — Controller](media/Controller.png)](media/Controller.png) | [![Pariah Launcher — Dependencies](media/Dependencies.png)](media/Dependencies.png) |

## Creative ALchemy in Pariah

**Audio** checks for the Windows application and the Pariah audio DLL separately. A detected DLL means the file is present. It does not confirm that EAX is active.

For compatible Creative devices, choose **Download & install** and review the [official Creative license](https://support.creative.com/downloads/download.aspx?nDownloadId=13175) in your browser. After downloading, return to **Audio** within 15 minutes or use **Choose installer** to select `ALMY_PCW8APP_LB_1_45_01.exe`. The launcher verifies the signature and publisher before asking you to start Windows setup. Use **Refresh** to check the result.

ALchemy is optional and installed system-wide. Its installer is separate from the ZIP. Detection and rejection of an unsigned test file were verified. A full installation has not been tested.

## Local saves and recovery

Campaign files stay in **Saves/SavedGame**. Keep the **Saves**, **SavesTemp**, **System** and **PariahData** folders together when moving your installation. Before launch, the launcher backs up changed campaign progress in **PariahData/Campaign**. You can also back up manually and restore a complete snapshot from **Profiles & backups**. Configuration backups are separate.

## Ultrawide preset

The original camera crops the view on wide screens. The preset sets a **110° camera FOV** and adjusts ten first-person models individually. It moves the ammo counter to 88.5% of the screen width and repositions the vehicle health bar. You can change each of these values separately.

If a weapon fills too much of the screen, raise its **Weapon FOV** by a couple of degrees. You can also move it forward, sideways or down without changing the camera view. Reset one weapon at a time to compare it with the preset.

## Change in-game font sizes

Make pickup messages bigger while keeping menu rows compact. **HUD & text** has five independent font size controls for **in-game messages, pause objectives, menu options, headings and the Back button**. The preview updates as you move the sliders. Check the final spacing in the game.

## All settings

| Launcher page | Available controls |
| --- | --- |
| **Display & camera** | Internal resolution for gameplay and menus, windowed or fullscreen mode, borderless mode with dgVoodoo2, refresh rate, vertical sync dgVoodoo FPS limit from 30 to 360 or Native, and campaign FOV from 60° to 140°. |
| **Weapons** | Per-model FOV from 40° to 120°, depth, horizontal offset, height and individual reset. Models include Frag Rifle, Grenade Launcher, Rocket Launcher, Detonator, Plasma Gun, Titan’s Fist, Sniper Rifle, Bulldog, Bone Saw and Healing Tool. |
| **HUD & text** | Five font sizes with live preview, HUD scale and visibility, ammo and vehicle bar positions, crosshair size, opacity and visibility, weapon information, player status, score and message sound. |
| **Graphics** | Brightness, contrast, gamma, anisotropic and trilinear filtering, flash fix, detail textures, high-detail models, detailed shadows, triple buffering, reduced input lag, bump mapping, reflections, preloading, post-processing, screen flashes, impact decals, light halos, projectors and vegetation. |
| **Controller** | Eight selectable device slots, live button, stick and trigger readings, move and aim dead zones, aim speed, trigger threshold, vertical inversion, stick swap, button remapping, layout reset, independent paddles where available, raw buttons, axes, reversed axes and hat directions. |
| **Mouse & input** | Local player profile, mouse capture, overall and per-axis sensitivity, inverted Y, smoothing mode and strength, native joystick toggle. |
| **Audio** | Creative ALchemy detection and guided setup, effects, music and voice levels, EAX, 3D audio, reverse stereo and channel count. |
| **dgVoodoo 2** | Output resolution, aspect ratio or stretch, centering, antialiasing, filtering, forced VSync, watermark, output API and wrapper installation. |
| **Profiles & backups** | Apply the ultrawide preset, import or export a .pariah profile, restore a dated backup and review affected files. Reset individual settings, reload from disk, save or save and launch. |

Available controls depend on your installed files. The engine, wrapper and graphics driver can override some settings.

**Resolution choices** include 1280 × 720, 1920 × 1080, 2560 × 1080, 2560 × 1440, **3440 × 1440**, 3840 × 1600, 3840 × 2160, 5120 × 1440 and 5120 × 2160. Native 5K2K is experimental. For a 5K2K display, try the tested 3440 × 1440 internal resolution with Desktop output first.

### Included components

The launcher embeds the ultrawide patches, controller fix, [SDL 3.4.22](SDL-LICENSE.txt) and the original x86 D3D8.dll and dgVoodoo.conf from [Dégé’s dgVoodoo 2.87.8](https://github.com/dege-diosg/dgVoodoo2/releases/tag/v2.87.8) for Pariah. [Redistribution terms](https://dgvoodoo2.dege.freeweb.hu/dgVoodoo2/ReadmeGeneral_page/). Disable or re-enable the included wrapper on its own page. Select Native to remove its FPS cap. VSync and driver settings can still limit FPS. Existing dgVoodoo 2.8 installations can keep their files. Creative ALchemy is separate and optional.

## Controller layout

SDL 3 recognizes many Xbox, PlayStation, Nintendo and generic controllers. **Xbox Elite Series 2 was tested in gameplay at 1440p ultrawide.** Other models depend on SDL and the connection mode. Select a different slot if the device order changes.

| Control | Default action |
| --- | --- |
| Left stick / right stick | Move or drive / aim or move the menu pointer |
| Left trigger / right trigger | Zoom / fire or click |
| A / B / X / Y on Xbox | Jump / crouch / reload / next weapon |
| Left bumper / right bumper | Use or enter and exit vehicles / previous weapon |
| Left stick click / right stick click | Dash or handbrake / melee or vehicle alternate fire |
| D-pad up / down | Heal / weapon menu |
| D-pad left / right | Previous / next weapon |
| View / Menu | Objectives / pause or back |

The fix translates inputs into default PC keys and mouse movement while the launched game has focus. Movement is digital and aiming uses a progressive curve. Custom keyboard bindings can change the actions. Turn off other remappers to avoid double input. Turning the fix off and saving restores the prior native joystick setting.

Use **Raw input** for unmapped joysticks. Match the live button numbers, axes and hat directions to each control. Independent paddle support depends on what the device exposes. The tested Elite profile reported zero independent paddles. Buttons assigned in Xbox Accessories still act as their mapped buttons. The launcher does not add rumble or replace in-game key prompts.

## Profiles and recovery

Export different setups as **.pariah** files. They include controller mappings and exclude player names and individual mouse settings. Imports take effect when saved. Campaign FOV applies to recognized profiles.

The launcher verifies the five supported packages and backs up each changed file before replacing it. Close the game and use **Profiles & backups** to restore a launcher backup. Restoring replaces the listed files in full and creates another backup first. For older manual backups, copy the saved System folder back with the game closed. [Technical notes and troubleshooting](TUNING.md)

## Campaign gallery

These full-resolution captures show the ultrawide preset used as the starting point for this release.

[![View down the stairs with the reticle centered between yellow railings](media/v6-stairs.jpg)](media/v6-stairs.jpg)

| Grenade launcher | In combat |
| --- | --- |
| [![Grenade launcher and ammo counter](media/v6-launcher.jpg)](media/v6-launcher.jpg) | [![Target on the lower catwalk](media/v6-combat.jpg)](media/v6-combat.jpg) |

## Project and credits

Created by [SkyforgerPT](https://github.com/marcomartins20) for Digital Extremes’ Pariah. This independent community project includes no game packages or saves. Game imagery belongs to its respective rights holders. See the [SDL license](SDL-LICENSE.txt), [PCGamingWiki](https://www.pcgamingwiki.com/wiki/Pariah) and [WSGF](https://www.wsgf.org/dr/pariah).

**Version history** · 1.0 was the standalone ultrawide fix, originally published under the preset revision tag [v6.0](https://github.com/marcomartins20/pariah-ultrawide-fix/releases/tag/v6.0). 1.1 is the first full launcher release. [Release notes](RELEASE.md) · [Checksums](SHA256SUMS.txt)

## Build the WinUI 3 interface

Install the .NET 8 SDK and a Windows SDK. Run `dotnet publish UI/Hub.csproj -c Release -o LauncherUI` on Windows x64. Keep the published folder beside the launcher executable. Source builds use the game-specific build steps above.
