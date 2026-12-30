# Pariah Launcher 1.2 Beta 2 by SkyforgerPT · Technical notes

[Installation and feature list](README.md) · [Release notes](RELEASE.md)

## Preset and compatibility

The preset targets the Windows 1.03 campaign at 3440 × 1440. The launcher checks compatibility against the five package hashes in [Targets.cs](src/Targets.cs). Before comparing SHA-256 values, it normalizes only the editable fields in an in-memory copy. This allows custom values while detecting unexpected changes elsewhere.

| File | Editable floats | Ultrawide preset |
| --- | ---: | --- |
| Engine.u | 3 | Camera FOV 110° |
| VehicleWeapons.u | 40 | Ten model FOVs from 69° to 84° and individual X, Y and Z offsets |
| XInterfaceHuds.u | 8 | Ammo X 0.885 and vehicle bar X 0.4536 |
| XInterface.u | 9 | Menu options 0.55, headings 0.58, Back 0.54, local messages 1.50 |
| XInterfaceCommon.u | 2 | Pause objectives 0.55 |

The preset sets HUD scale to 0.5. X positions represent fractions of the viewport width. Changing camera FOV also updates supported campaign profile settings. Applying the preset replaces pending visual edits and keeps controller settings. Check the resolution before saving.

## Saving and recovery

The launcher remembers the installation in PariahData\folder.txt. Controller overrides use the PariahLauncher.Controller section of Pariah.ini. Each save lists the files it will change. The launcher checks the originals, creates PariahData/Backups/Pariah-backup-*/System with a Launcher.sha256 manifest, verifies replacements and attempts rollback if a write fails.

Only launcher backups with a manifest appear under Profiles & backups. Restore the original backups in reverse chronological order to undo several saves. Each restoration creates a new backup. Copy campaign saves separately before moving an installation. Avoid sharing profile files, personal folder paths or backups in public reports.

## Troubleshooting

- **Creative ALchemy.** Download detection runs while Audio is active. If the file was saved elsewhere, select it manually. Setup requires a valid Creative signature and confirmation. A local dsound.dll can exist without the Windows application.

- **Incompatible package.** Restore the matching Windows 1.03 files. Report the edition, filename and SHA-256 without uploading game files.
- **Unexpected resolution.** The game video menu can override viewport keys. Close the game, reload the installation and reapply the preset before choosing your resolution. The launcher updates windowed, fullscreen and menu viewports.
- **A weapon feels too close.** Increase its FOV in small steps and check zoom in gameplay. Adjust height and depth independently.
- **Duplicate controller actions.** Disable other remappers. Start through Save & play. Check the slot, raw mappings and the default PC bindings.
- **Explosion flashes.** Try Flash fix in Graphics. It controls HasNVidiaTexM32Tex. For missing audio, try disabling EAX and 3D audio.
- **Compatibility.** Native 5120 × 2160, multiplayer and other controller models were outside the confirmed gameplay test.

## Build

Prepare the wrapper with dependencies.ps1. Alternatively, download [the official archive](https://github.com/dege-diosg/dgVoodoo2/releases/download/v2.87.8/dgVoodoo2_87_8.zip), verify SHA-256 `8f711a0cadd8d9b74a5092c2cc2805a07c5ace9940d5acd5e2eaf8007c979b9f`, and copy MS/x86/D3D8.dll and dgVoodoo.conf to deps/ without changing their contents. Run build.cmd with the 64-bit Windows .NET Framework 4.8 compiler and WPF. The build embeds the campaign image, the unmodified [SDL 3.4.22 x64 runtime](https://github.com/libsdl-org/SDL/releases/tag/release-3.4.22) and its [license](SDL-LICENSE.txt). When needed the launcher extracts SDL and its license to PariahData\SDL-3.4.22 and checks them against the embedded copies. The compiler may produce different hashes on rebuild. SHA256SUMS.txt identifies the distributed binaries.

