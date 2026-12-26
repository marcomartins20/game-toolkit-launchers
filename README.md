# Pariah Ultrawide Launcher 1.1

**[Download the Windows launcher](https://github.com/marcomartins20/pariah-ultrawide-fix/releases/download/v1.1/Pariah-Launcher.exe)** · [Full package](https://github.com/marcomartins20/pariah-ultrawide-fix/releases/download/v1.1/Pariah-Ultrawide-Launcher-v1.1.zip) · [Installation](#installation) · [All settings](#all-settings) · [Controller layout](#controller-layout)

**Tested in the single-player campaign at 3440 × 1440 (21:9) with an Xbox Elite Series 2.**

[![Pariah on the upper catwalk with the objective, weapon and ammunition counter visible at 3440 × 1440](media/v6-defence.jpg)](media/v6-defence.jpg)

*Pariah (2005) at 1440p ultrawide with the 110° camera preset. [Open the full frame](media/v6-defence.jpg) or [see more gameplay](#campaign-gallery).*

**Version 1.0** brought the ultrawide fix to Pariah. **Version 1.1** puts it inside a Windows launcher. Start with the tested 21:9 preset, then fine-tune the camera, weapons, HUD and text before you play. You can also play the campaign with a controller, drive vehicles and navigate menus.

## Ultrawide first

The original camera crops the view on wide screens. The preset sets a **110° camera FOV** and adjusts ten first-person models individually. It moves the ammo counter to 88.5% of the screen width and repositions the vehicle health bar. You can change each of these values separately.

| Camera and resolution | Weapon position |
| --- | --- |
| [![Display and camera controls](media/Display.png)](media/Display.png) | [![Weapon FOV and position controls](media/Weapons.png)](media/Weapons.png) |

If a weapon fills too much of the screen, raise its **Weapon FOV** by a couple of degrees. You can also move it forward, sideways or down without changing the camera view. Reset one weapon at a time to compare it with the preset.

## Change in-game font sizes

Make pickup messages bigger while keeping menu rows compact. **HUD & text** has five independent font size controls for **in-game messages, pause objectives, menu options, headings and the Back button**. The preview updates as you move the sliders. Check the final spacing in the game.

| Text preview and font sizes | Live controller test |
| --- | --- |
| [![Independent font size sliders and preview](media/HUD.png)](media/HUD.png) | [![Xbox Elite Series 2 detected in the controller panel](media/Controller.png)](media/Controller.png) |

## Installation

1. Start with a working **Windows copy of Pariah 1.03** in a writable folder. Run it once, create a profile and exit. Back up your game and saves. The [1.03 update](https://community.pcgamingwiki.com/files/file/551-pariah-v103-patch/) is available on PCGamingWiki. The Russian 1.078 edition is incompatible.
2. Run **Pariah-Launcher.exe** on 64-bit Windows with .NET Framework 4.8. The standalone executable is unsigned and includes SDL 3. The game and optional dgVoodoo2 wrapper are separate.
3. Click **Select game…** and choose **System/Pariah.exe**. The launcher remembers the folder. You can also place the launcher beside the System folder.
4. For a fresh ultrawide setup, open **Profiles & backups → Apply ultrawide preset**. Choose a resolution your monitor supports. If you already use the fix, start from your current settings and skip the preset.
5. For a gamepad, open **Controller**, choose the slot that shows your device and turn **Controller fix** on. Check the live readings, then click **Save & play**. Review the files listed before confirming.

Keep the launcher running for controller input. The display, font and weapon changes stay saved if you start the game directly. After playing, use **Reload** before editing again.

## All settings

| Launcher page | Available controls |
| --- | --- |
| **Display & camera** | Internal resolution for gameplay and menus, windowed or fullscreen mode, borderless mode with dgVoodoo2, refresh rate, vertical sync and campaign FOV from 60° to 140°. |
| **Weapons** | Per-model FOV from 40° to 120°, depth, horizontal offset, height and individual reset. Models include Frag Rifle, Grenade Launcher, Rocket Launcher, Detonator, Plasma Gun, Titan’s Fist, Sniper Rifle, Bulldog, Bone Saw and Healing Tool. |
| **HUD & text** | Five font sizes with live preview, HUD scale and visibility, ammo and vehicle bar positions, crosshair size, opacity and visibility, weapon information, player status, score and message sound. |
| **Graphics** | Brightness, contrast, gamma, anisotropic and trilinear filtering, flash fix, detail textures, high-detail models, detailed shadows, triple buffering, reduced input lag, bump mapping, reflections, preloading, post-processing, screen flashes, impact decals, light halos, projectors and vegetation. |
| **Controller** | Eight selectable device slots, live button, stick and trigger readings, move and aim dead zones, aim speed, trigger threshold, vertical inversion, stick swap, button remapping, layout reset, independent paddles where available, raw buttons, axes, reversed axes and hat directions. |
| **Mouse & input** | Local player profile, mouse capture, overall and per-axis sensitivity, inverted Y, smoothing mode and strength, native joystick toggle. |
| **Audio** | Effects, music and voice levels, EAX, 3D audio, reverse stereo and channel count. |
| **dgVoodoo 2** | Output resolution, aspect ratio or stretch, centering, antialiasing, filtering, forced VSync, watermark and frame rate limit. Set the limit to 0 for uncapped output. |
| **Profiles & backups** | Apply the ultrawide preset, import or export a .pariah profile, restore a dated backup and review affected files. Reset individual settings, reload from disk, save or save and launch. |

Available controls depend on your installed files. The engine, wrapper and graphics driver can override some settings.

**Resolution choices** include 1280 × 720, 1920 × 1080, 2560 × 1080, 2560 × 1440, **3440 × 1440**, 3840 × 1600, 3840 × 2160, 5120 × 1440 and 5120 × 2160. Native 5K2K is experimental. For a 5K2K display, try the tested 3440 × 1440 internal resolution with Desktop output first.

### Optional dgVoodoo2 setup

Back up any existing wrapper. Place the 32-bit **MS/x86/D3D8.dll** and **dgVoodoo.conf** from [dgVoodoo2](https://github.com/dege-diosg/dgVoodoo2/releases) beside Pariah.exe, then reload the installation. Use one D3D8 wrapper at a time. Desktop output scales the image to the monitor independently of the internal resolution.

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

These full-resolution captures show the ultrawide preset carried forward into 1.1.

[![View down the stairs with the reticle centered between yellow railings](media/v6-stairs.jpg)](media/v6-stairs.jpg)

| Grenade launcher | In combat |
| --- | --- |
| [![Grenade launcher and ammo counter](media/v6-launcher.jpg)](media/v6-launcher.jpg) | [![Target on the lower catwalk](media/v6-combat.jpg)](media/v6-combat.jpg) |

## Project and credits

Created by [marcomartins20](https://github.com/marcomartins20) for Digital Extremes’ Pariah. This independent community project includes no game packages or saves. Game imagery belongs to its respective rights holders. See the [SDL license](SDL-LICENSE.txt), [PCGamingWiki](https://www.pcgamingwiki.com/wiki/Pariah) and [WSGF](https://www.wsgf.org/dr/pariah).

**Version history** · 1.0 was the standalone ultrawide fix, originally published under the preset revision tag [v6.0](https://github.com/marcomartins20/pariah-ultrawide-fix/releases/tag/v6.0). 1.1 is the first full launcher release. [Release notes](RELEASE.md) · [Checksums](SHA256SUMS.txt)