# Pariah Ultrawide Fix

**[Download the latest patch for Windows](https://github.com/marcomartins20/pariah-ultrawide-fix/releases/latest/download/Pariah-Ultrawide-v6.0.zip)** · [Release notes](https://github.com/marcomartins20/pariah-ultrawide-fix/releases/latest)

**Windows · Pariah 1.03 · 3440 × 1440 · Single-player · v6.0**

[Português](LEIA-ME.md) · [Installation](#installation) · [Tuning notes](TUNING.md) · [Recovery](#recovery)

![Pariah v6.0 with the defence objective, weapon and HUD visible across the upper catwalk](media/v6-defence.jpg)

*Pariah Ultrawide Fix v6.0 · 3440 × 1440 · 110° camera FOV · [More screenshots](#campaign-gallery)*

Digital Extremes’ **Pariah** (2005) takes you across a hostile Earth as Dr. Jack Mason. A prison transport goes down, the prisoner in your care disappears, and the search takes you from rocky passes into industrial compounds. You can spend weapon energy cores to upgrade your equipment along the way.

The original ultrawide view loses vertical coverage. This community patch opens up the camera, adjusts ten first-person models individually, and repositions the HUD. Smaller menu labels leave more room between rows while larger in-game messages make pickups easier to read.

| Area | Preset |
|---|---|
| Camera | 110° horizontal FOV in three engine defaults and supported profile settings |
| First person | 69–84° model FOV, with individual position offsets |
| HUD | Six ammo anchors at 88.5% of screen width, adjusted vehicle health bar |
| Text | Separate scales for options, headings, objectives, Back and local messages |
| Display | 3440 × 1440 logical viewport, optional desktop output through dgVoodoo2 |

## Installation

1. Start with a **working Windows copy of Pariah 1.03** in a writable folder. Run the game once, create a profile, then exit. See [the official 1.03 update on PCGamingWiki](https://community.pcgamingwiki.com/files/file/551-pariah-v103-patch/). The Russian 1.078 edition is incompatible.
2. Back up your game and saves. For desktop scaling, set up [dgVoodoo2](https://github.com/dege-diosg/dgVoodoo2/releases) first using the instructions below.
3. Extract the complete ZIP outside the game directory. Open **bin/Pariah-Ultrawide.exe**. If building from source, run **build.cmd** first. The unsigned console tool uses Windows .NET Framework 4.x.
4. Paste the path to the folder containing **System**, press Enter and review the plan. Type **YES** to apply. The program checks all five package hashes before writing and creates a dated backup of changed files.
5. Start **System/Pariah.exe** directly. Check the pause menu, swap weapons and collect ammunition. No background launcher is required.

The patch includes no game packages, wrapper DLLs, keys or saves. The game must already launch on your PC. The tool leaves the executable, disc checks, audio components and campaign files alone.

### Optional desktop scaling

For the tested wrapper setup, place the 32-bit **MS/x86/D3D8.dll** and **dgVoodoo.conf** from the official dgVoodoo2 distribution beside Pariah.exe. Keep a copy of any existing wrapper first. Avoid mixing multiple D3D8 wrappers. The installer detects dgVoodoo by product name and configures desktop output, aspect-preserving scaling and a borderless window request. Windows may still show the title bar or taskbar.

Without that pair, the installer requests 3440 × 1440 fullscreen. Only use this fallback on a display supporting that mode. **5120 × 2160 is experimental** via desktop scaling. The game’s logical viewport remains 3440 × 1440. Native 5K2K rendering and multiplayer have not been verified.

## Recovery

Close the game. Open the **Pariah-backup-…** folder created in the game root. Copy its **System** folder back over the game's **System**. This restores the state immediately before that run, including any earlier mods. Keep newer INI settings separately if you changed them afterwards. For multiple installs, restore in reverse order.

Campaign progress normally lives in **Saves/SavedGame**. Keep **Save**, **Saves** and your profile INIs together when moving your installation. Avoid publishing backups or logs containing profile names.

## If something looks wrong

- **Unknown package** — Installation stops before writing. Compare the filename and SHA-256 with [the supported inputs](src/Targets.cs). Use the matching 1.03 files from your backup. Report the hash and edition without uploading the game.
- **Resolution changed** — The video menu can reset viewport settings. Exit and run the tool again. Check all six viewport keys under `[WinDrv.WindowsClient]` in Pariah.ini.
- **Flashes during explosions** — The preset sets `HasNVidiaTexM32Tex=1` under `[D3DDrv.D3DRenderDevice]`. See [PCGamingWiki’s troubleshooting notes](https://www.pcgamingwiki.com/wiki/Pariah#Issues_fixed).
- **Missing audio** — The reference setup had EAX disabled. Try disabling EAX in-game if sounds drop out. This installer does not replace OpenAL or apply an audio mod.
- **Intro videos** — [PCGamingWiki](https://www.pcgamingwiki.com/wiki/Pariah#Skip_intro_videos) describes an optional workaround. To keep it reversible, move `Cinematics/NTSC/Chapter01Scene0.bik` to a backup folder and put it back to restore the opening.

## Campaign gallery

Captured in Pariah with v6.0 installed. Open any image to inspect the full 3440 × 1440 frame.

![Stairs and yellow handrails surrounding the central reticle](media/v6-stairs.jpg)

*The lower landing stays visible between the weapon and the railings.*

| Grenade launcher | In combat |
| --- | --- |
| [![Grenade launcher and ammunition counter in the upper right](media/v6-launcher.jpg)](media/v6-launcher.jpg) | [![Red reticle over an enemy below the catwalk](media/v6-combat.jpg)](media/v6-combat.jpg) |

<details>
<summary>Archive · Before the patch</summary>

![Find Karina objective and original HUD in the canyon](media/pariah-00005.jpg)

This earlier 5120 × 2160 capture shows a different area. It predates the patch and does not demonstrate v6.0 at 5K2K.

</details>

## Credits and references

Community preset by [marcomartins20](https://github.com/marcomartins20). Game by Digital Extremes. Screenshots show Pariah and belong to their respective rights holders. This project is independent of the developer and publishers.

[PCGamingWiki — Pariah](https://www.pcgamingwiki.com/wiki/Pariah) covers the release, viewport settings, HUD, compatibility and troubleshooting. [WSGF](https://www.wsgf.org/dr/pariah) provides widescreen context. [Dege’s dgVoodoo2 releases](https://github.com/dege-diosg/dgVoodoo2/releases) provide the optional Direct3D wrapper.
