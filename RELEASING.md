# Publishing one game

Keep the original repositories available for downloads. Existing clients query their own GitHub releases and expect numeric tags. All new source changes belong here.

1. Choose a folder ID from [channels.json](channels.json). Update the version in the project and its guide. Build and test that game with its matching runtime. Keep ZIPs and notes outside the checkout.
2. Commit and push to main. Include the central source tag URL in the notes. Sign in to GitHub CLI with release access to both repositories.
3. Preview the destinations with PowerShell 7. The example uses a hypothetical version.

~~~powershell
./Publish-Launcher.ps1 -Game pariah -Version 1.5.0 -Zip ../Pariah-Toolkit-Launcher-1.5.0.zip -Notes ../notes.md -WhatIf
~~~

4. Check the game, commit and ZIP contents. Remove the preview switch to publish. The script creates a game-specific release here and then publishes the same ZIP as v1.5.0 in the original Pariah repository. Its tag there points at legacy code. Use the central tag for the matching source.
5. Check both downloads and test the in-app update from the previous version. If only the second upload fails, verify the central asset and publish just the missing channel release with the identical file. Never replace an existing release.

The preview checks naming and destinations only. No build or publication runs automatically on push.
