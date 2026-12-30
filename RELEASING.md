# Publishing one game

All source, releases and update channels live in this repository. Historical tags retain the original project root. New tags point at monorepo commits.

1. Choose the folder ID and ZIP prefix from [channels.json](channels.json). Update the version in the application, build from its directory and test with the matching runtime. Keep release files outside the checkout. Leave version.txt unchanged until the release is available.
2. Commit and push the source to main. Sign in to GitHub CLI. Preview with PowerShell 7 using the appropriate game and version.

~~~powershell
./Publish-Launcher.ps1 -Game pariah -Version 1.5.0 -Zip ../Pariah-Toolkit-Launcher-1.5.0.zip -Notes ../notes.md -WhatIf
~~~

3. Check the target. Remove the preview switch to create the release. Verify the uploaded ZIP, digest and clean installation.
4. Set Launchers/pariah/version.txt to 1.5.0 and update the release links in both the root and game README files to pariah-v1.5.0. Commit and push. Repeat only for the game being released.
5. Check the in-app update from a previous build that supports the new channel. Earlier builds need a manual download for the first upgrade.

Each launcher reads its own version.txt on main and requests that exact game tag from GitHub. Avoid using the repository-wide latest release for individual games.
