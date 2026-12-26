# Driver San Francisco Launcher 1.0

**3440×1440 Ultrawide Fix · Local Portable Saves · Five reversible mods**

Windows launcher for Driver: San Francisco v1.04. Your progress, replays, controls and graphics settings travel with the game in the **Save** folder next to **Driver.exe**.

This repository contains the launcher source and build instructions. Supply your own game files and mods to build a personal copy.

## Play

1. Place your built **Launcher.exe** beside **Driver.exe** in a writable local folder. Keep the English game resources installed.
2. Open **Display** and choose 3440 × 1440 for the ultrawide patch. For a 16:9 screen, clear **Ultrawide fix** under **Mods** and select a matching resolution.
3. Choose **Select all five mods** to enable the full setup. **Save** applies your choices. **Reload** discards unsaved edits. **Play** saves and starts the game.
4. Use **Launcher.exe** every time. Starting Driver.exe directly bypasses portable saves.

Save and Play configure English menus, subtitles, dialogue and video audio. The subtitle display switch remains an in-game setting.

## Local saves and recovery

During play the launcher temporarily redirects the game's Documents folder to the local **Save** folder using a Windows junction. An existing regular Documents save folder is set aside and restored after exit. Existing unrelated junctions stop launch. If interrupted, reopen the launcher from the same location before moving the game.

An existing **! Portable Save** folder becomes **Save** on first start if Save does not exist. To import a previous profile, copy the contents of your game-specific Documents folder into Save with the launcher closed. Keep a separate backup first.

**Profiles** opens Save and Backups and lets you create or restore a snapshot. Select the snapshot's Save folder containing autosave.dat. Restoring replaces the entire portable profile after making a safety copy. Automatic backups include replays and can grow large. Review older copies periodically.

## Supported mods and local build inputs

| Mod | File under inputs |
| --- | --- |
| [3440×1440 Ultrawide Fix](https://community.pcgamingwiki.com/files/file/1987-driver-san-francisco-ultrawide-fix/) | Driver.exe |
| [Shiny Roads](https://www.nexusmods.com/driversanfrancisco/mods/14) | Install/san_francisco.dngc |
| [Uplay & Deluxe Events](https://community.pcgamingwiki.com/files/file/3323-driver-san-francisco-uplay-deluxe-events/) | media/ScriptsLuaScripts.fchunk |
| [Post Process Re-Enabled](https://www.nexusmods.com/driversanfrancisco/mods/6) | media/SfxMisc.fchunk |
| [Character Skin and Cloth Fix](https://www.nexusmods.com/driversanfrancisco/mods/13) | d3d9.dll, DX9Settings.ini and shaderoverride/PixelShaders/{CBD12B2F,CCDC84BE}.txt |

## Build on Windows

1. Use Windows PowerShell and the .NET Framework 4.x C# compiler. Create **inputs** next to build.ps1.
2. Copy the modded files listed above into inputs, preserving subfolders. For each of the first four files, place its unmodified v1.04 counterpart alongside it with **.bak** appended, for example **inputs/Driver.exe.bak**. Verify that each pair belongs to the same game build. Use only trusted components.
3. Run `.\build.ps1` from PowerShell. Optionally supply your own icon.ico. Copy the resulting Launcher.exe into the game directory.
4. Keep generated files private. The launcher embeds compressed differences and shader components. Respect each author's distribution terms.

The launcher compares SHA-256 hashes before changing managed files and verifies patched output before replacement. Unrecognized versions block changes. The shader fix needs its DLL, configuration and shaders on disk while enabled. Disabling it removes the recognized DLL and leaves the settings and shaders available.

## Verification

Tested on an isolated local copy with all four file pairs and the shader components. Applying and reversing the patches reproduced the expected hashes. Save redirection, Documents restoration, profile backup and restore, and English configuration passed local checks. Gameplay and visual results still need in-game verification.
