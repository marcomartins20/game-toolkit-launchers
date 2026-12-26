NFSMW Toolkit Launcher 1.1.0  |  SkyforgerPT  |  Windows 11 x64

Extract this ZIP into the existing portable game folder beside speed.exe.
Keep LauncherUI intact. Run NFSMW Toolkit Launcher.exe.
No installer, BAT file, account or system-wide runtime installation is needed.
The game, profiles and third-party mods are not included.

Banner artwork loads from the installed game (Uninstall/uninst021.dat). To override it, add LauncherUI/cover.jpg. The image is not redistributed.

What's new in 1.1.0
Use Move to Saves on Overview or Saves to migrate ! Portable Save to Saves.
The game keeps its NFS Most Wanted subfolder. Existing destinations are never merged.
Green indicates installed or updated, yellow an available update, red a blocked release
or setup problem, and grey a missing or disabled component. Check Updates refreshes
all sources. At launch, checks older than six hours refresh in the background.
No files install automatically. A manual import re-enables a disabled plugin after
confirmation. Loaded last run means the DLL was observed in the game process.

First run
1. Open Dependencies and check the existing portable configuration.
2. Open Saves and select Back up now. Store another copy elsewhere if desired.
3. Choose Balanced or Quality. Review the pending changes on Overview.
   Save writes the settings. Play saves pending changes and launches speed.exe.
   Refresh reloads from disk. No preset is applied just by starting the launcher.
4. Use Windows display settings for native desktop resolution. Simulation rate
   controls game timing. It is not a frame cap. For timing issues, try 60.
5. Keep Xtended Input as the sole controller handler if it is installed.

Mod Finder
Check Updates queries official GitHub release feeds and searches the approved
catalog and available release notes. Source opens the publisher's page.
Install and Update apply verified packages immediately after backup. When
GitHub supplies a SHA-256 digest it is checked. For older packages or local
imports check the source and hash yourself before accepting. A filename or a
matching processor type alone cannot establish trust. The toolkit only writes
the named files for the selected mod. It migrates legacy Xtended Input defaults and preserves other configuration
files and does not migrate changed INI schemas. Compare release notes first.
Some titles require an author download, ZIP import or external data editor.
Author guide entries are references only. No car packs or graphic overhauls.
The optional Fusion Fix preview is a separate migration. Keep Widescreen Fix
for this portable profile. Fusion Rain Droplets is gated on Fusion Fix.
Check executable compatibility before installing MWCrashFix or Mets plugins.
Install Custom Menus before Camera Settings. Never stack controller handlers.
Do not update every plugin simultaneously. Test one at a time.
Use Updates to check GitHub for new toolkit releases and mod versions.
An unavailable feed does not prevent offline settings or local imports.

Recovery
Close the game. Saves shows the 50 newest automatic and manual snapshots.
Choose Restore to roll back the files represented in one snapshot. No other
save profiles are removed. Restore first backs up the current files.
Backups are local ZIPs in LauncherData/Backups. Keep them private and only
restore your own backups. No cloud uploads occur. Disabled mods end in .off.
The launcher does not modify speed.exe or rewrite vehicle or track archives.

Build
Source is under LauncherUI/Source. To rebuild copy its contents to the game
root beside LauncherUI. Run Build-Toolkit.ps1 with the matching .NET 8 SDK,
Windows App SDK assemblies in LauncherUI and .NET Framework compiler.
Tested offline with copied settings, profile snapshots, filtered ZIP extraction,
a full INI round trip and renders of all 12 screens. Live downloads and races
require separate validation.





