## Pariah Launcher 1.2 Beta 2 by SkyforgerPT

**Only 3440 × 1440 has been tested in ultrawide gameplay.** Other ultrawide modes, including 5120 × 2160 (5K2K), are experimental. Some menu, objective and HUD text may still appear too large or too small.

## Creative ALchemy in Beta 2

**Audio** checks for the Windows application and the Pariah audio DLL separately. A detected DLL means the file is present. It does not confirm that EAX is active.

[![Audio with separate Windows and Pariah detection](media/Audio.png)](media/Audio.png)

For compatible Creative devices, choose **Download & install** and review the [official Creative license](https://support.creative.com/downloads/download.aspx?nDownloadId=13175) in your browser. After downloading, return to **Audio** within 15 minutes or use **Choose installer** to select `ALMY_PCW8APP_LB_1_45_01.exe`. The launcher verifies the signature and publisher before asking you to start Windows setup. Use **Refresh** to check the result.

ALchemy is optional and installed system-wide. Its installer is separate from the ZIP. Detection and rejection of an unsigned test file were verified. A full installation has not been tested.

## Installation

Extract **Pariah Launcher.exe** next to the **System** folder of a working Windows copy of Pariah 1.03. Start the game once and create a profile first. Requires 64-bit Windows and .NET Framework 4.8.

- Keep local campaign saves, profiles, settings and backups with the game. Use **Profiles & backups** to restore progress.
- Adjust camera FOV, ten weapon models, HUD positions and five font sizes. Apply the 3440 × 1440 preset only if you want to replace your current tuning.
- Connect a controller to unlock remapping and live input. SDL 3.4.22 is embedded.
- Install the optional dgVoodoo 2.87.8 wrapper from the launcher for borderless play, output scaling and FPS limits. Existing wrappers are protected.

![Display and frame limit](media/Display.png)
![Campaign at 3440 × 1440](media/v6-defence.jpg)
![HUD and font controls](media/HUD.png)

Thanks to the SDL contributors and Dégé. The game, patch 1.03, Creative ALchemy and personal data are excluded.

