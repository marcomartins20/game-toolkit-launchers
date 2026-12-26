# Technical notes · v6.0

## What the installer checks

The reference is the Windows 1.03 System archive used during development. A matching version number alone does not guarantee matching files. The [target manifest](src/Targets.cs) contains input SHA-256 allowlists, absolute byte offsets, little-endian float values and expected output SHA-256 hashes. Only the five listed Unreal packages are patched. All checks run before installation. Each changed file gets a backup and a verified temporary replacement. On write failure the tool attempts to restore completed replacements.

| Package | Float fields | Purpose |
|---|---:|---|
| Engine.u | 3 | Camera defaults, 70° → 110° on the reference build |
| VehicleWeapons.u | 40 | DisplayFOV and three PlayerViewOffset components for each model |
| XInterfaceHuds.u | 8 | Ammo X 0.885, vehicle bar and background X 0.4536 |
| XInterface.u | 9 | Option scale 0.55, title 0.58, Back 0.54, local messages 1.50 |
| XInterfaceCommon.u | 2 | Pause objectives 0.55 |

## First-person models

Offsets below are rounded for readability. Each row corresponds to four consecutive entries in the VehicleWeapons target array. The offsets are in game units.

| Class | FOV | X | Y | Z |
|---|---:|---:|---:|---:|
| FragRifle | 74° | 19.645 | 6.073 | -28.768 |
| GrenadeLauncher | 76° | 9.735 | 8.044 | 4.941 |
| VGRocketLauncher | 84° | 31.482 | 11.449 | -3.271 |
| GrenadeDetonator | 76° | 3.245 | 10.268 | 8.364 |
| PlayerPlasmaGun | 69° | 21.828 | 10.832 | -3.986 |
| TitansFist | 82° | 47.549 | 18.999 | -39.040 |
| SniperRifle | 84° | 22.037 | 11.449 | -33.615 |
| VGAssaultRifle | 84° | 22.037 | 11.449 | -33.615 |
| BoneSaw | 84° | 23.612 | 8.178 | -28.578 |
| HealingTool | 84° | 23.612 | 8.178 | -35.774 |

## Configuration and scope

The tool edits existing INIs in place. It updates the six WinDrv.WindowsClient viewport values, StartupFullscreen, HudScale, the explosion workaround, VSync and 8× anisotropy. A wrapper may override filtering and sync. It updates existing DefaultFOV keys in DefUser.ini under Engine.PlayerController and in single-player profile sections under PariahSP.SinglePlayerController. It leaves debug settings, key bindings and save paths alone. No permanent launcher or registry change is involved.

The optional dgVoodoo2 path sets General ScalingMode to stretched_ar, GeneralExt WindowedAttributes to borderless, fullscreensize and FullscreenAttributes to fake, and DirectX Resolution to desktop. The Glide renderer is unaffected.

## Validation

From a Windows command prompt in the project directory, build with `build.cmd`. Replace the example path with your installation.

```bat
bin\Pariah-Ultrawide.exe --check "D:\Games\Pariah"
bin\Pariah-Ultrawide.exe --apply "D:\Games\Pariah"
bin\Pariah-Ultrawide.exe --check "D:\Games\Pariah"
```

The check is read-only. Apply skips the interactive prompt and requires the game to be closed. Exit code 1 means an error. A second check after installation should show zero updates.

| Check | Result |
|---|---|
| Reference backup → all five target hashes | Passed |
| Already patched installation, read-only | Passed, zero pending updates |
| Restore backup and compare original files | Passed |
| Unsupported modified package | Refused before writing |
| dgVoodoo preset and sample profile binding | Passed in a staging folder |
| 3440 × 1440 campaign | Earlier HUD, weapon and pause revisions observed in play |
| Final V6 spacing, every weapon animation, vehicle centre | Further visual checks needed |
| Native 5120 × 2160, multiplayer, other localizations | Untested |

## Revision history

- **V6** · Shared list labels reduced from 0.60 to 0.55.
- **V5** · Smaller headings, Back and objectives. Local message scale raised from 1.20 to 1.50.
- **V4** · Added 9° to the previous model FOVs and increased forward offsets by 6%.
- **V3** · Adjusted pause and controls labels, local messages and the vehicle health bar.
- **V2 and base preset** · Ammo placement, 110° camera, per-model offsets and display settings.

For context on the original campaign see [WorthPlaying’s PC review](https://worthplaying.com/article/2005/10/16/reviews/28242-pc-review-pariah/).
