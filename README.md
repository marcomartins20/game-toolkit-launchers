# Game Toolkit Launchers

**SkyforgerPT** · Windows x64 · 8 standalone launchers

Choose your game to find setup instructions, screenshots and compatibility notes. Each toolkit has its own portable ZIP and update channel. You need your own copy of the game.

| Game and setup guide | What you can do | Downloads |
| --- | --- | --- |
| [Black & White 2](Launchers/black-white-2/) | Switch between the base game and Battle of the Gods, with shared display settings and separate compatibility options. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/black-white-2-v1.1.0) |
| [Deadpool](Launchers/deadpool/) | Adjust ultrawide exploration and aiming FOV live, keep portable saves, skip studio logos and try 16× filtering or experimental MSAA. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/deadpool-v1.2.1) |
| [Driver: Parallel Lines](Launchers/driver-parallel-lines/) | Configure wheel input, camera behaviour, audio and widescreen fixes. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/driver-parallel-lines-v1.3.0) |
| [Driver: San Francisco](Launchers/driver-san-francisco/) | Tune steering, set frame limits and manage five supported mod imports. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/driver-san-francisco-v1.4.1) |
| [Need for Speed: Most Wanted (2005) · Black Edition](Launchers/nfsmw/) | Adjust widescreen rendering and HD reflections, compare mods and back up your progress. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/nfsmw-v1.1.0) |
| [Pariah](Launchers/pariah/) | Adjust camera and weapon FOV independently, scale the HUD and configure dgVoodoo. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/pariah-v1.4.0) |
| [Psi-Ops: The Mindgate Conspiracy](Launchers/psi-ops/) | Configure widescreen play, camera settings and Direct3D compatibility. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/psi-ops-v1.1.0) |
| [The Chronicles of Riddick](Launchers/riddick/) | Play both campaigns with portable saves, ultrawide fullscreen, a refresh-aware preset and optional studio logo skip. | [Latest release](https://github.com/marcomartins20/game-toolkit-launchers/releases/tag/riddick-v1.2.1) |

## Launcher previews

Select a screenshot to see the full gallery for that game.

| Black & White 2 | Deadpool | Driver: Parallel Lines | Driver: San Francisco |
| --- | --- | --- | --- |
| [![Black & White 2](Launchers/black-white-2/media/0.png)](Launchers/black-white-2/#screenshots) | [![Deadpool](Launchers/deadpool/docs/images/display.png)](Launchers/deadpool/#screenshots) | [![Driver: Parallel Lines](Launchers/driver-parallel-lines/docs/images/display.png)](Launchers/driver-parallel-lines/#screenshots) | [![Driver: San Francisco](Launchers/driver-san-francisco/docs/images/display.png)](Launchers/driver-san-francisco/#screenshots) |

| NFS Most Wanted | Pariah | Psi-Ops | Riddick |
| --- | --- | --- | --- |
| [![Need for Speed: Most Wanted (2005) · Black Edition](Launchers/nfsmw/docs/page0.png)](Launchers/nfsmw/#screenshots) | [![Pariah](Launchers/pariah/media/Display.png)](Launchers/pariah/#screenshots) | [![Psi-Ops: The Mindgate Conspiracy](Launchers/psi-ops/docs/images/display.png)](Launchers/psi-ops/#screenshots) | [![The Chronicles of Riddick](Launchers/riddick/media/Overview.png)](Launchers/riddick/#screenshots) |

> **Moving from the original repositories?** Download the current ZIP for your game once, even if its version number matches your installation. Replace the old launcher files after backing up saves and settings. The rebuilt launcher checks this repository for future updates to that game.

## Installation

1. Open the latest release for your game and download the **Toolkit Launcher ZIP** under Assets.
2. Check the game guide for the supported edition and any required patches.
3. Extract the package as described in the guide. Back up existing saves and settings before upgrading.

## Development

Edit the project under `Launchers/<game>/`. Build from that directory using its guide and the matching runtime files. Some projects require resources from their previous release. The source archive alone is not a playable package.

[Publishing a single launcher](RELEASING.md) · [Report an issue](https://github.com/marcomartins20/game-toolkit-launchers/issues)

Include the game, launcher version and Windows version in bug reports. Third-party components retain their respective licences.
