[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory)][string]$Game,
    [Parameter(Mandatory)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version,
    [Parameter(Mandatory)][string]$Zip,
    [Parameter(Mandatory)][string]$Notes
)
$ErrorActionPreference = 'Stop'
$channels = Get-Content "$PSScriptRoot/channels.json" -Raw | ConvertFrom-Json
if ($Game -cnotin $channels.PSObject.Properties.Name) { throw 'Unknown game ID' }
$prefix = $channels.$Game
$filename = Split-Path $Zip -Leaf
if ($filename -cne "$prefix-Toolkit-Launcher-$Version.zip") { throw "Expected $prefix-Toolkit-Launcher-$Version.zip" }
$central = 'marcomartins20/game-toolkit-launchers'
$tag = "$Game-v$Version"
$sha = git -C $PSScriptRoot rev-parse HEAD
$current = (Get-Content "$PSScriptRoot/Launchers/$Game/version.txt" -Raw).Trim()
if ([version]$Version -le [version]$current) { throw "Expected a newer version than $current" }
if ($LASTEXITCODE) { throw 'Missing source commit' }
if (!$PSCmdlet.ShouldProcess("$central@$tag", "Publish $filename from $sha")) { return }
if (!(Test-Path -LiteralPath $Zip -PathType Leaf) -or !(Test-Path -LiteralPath $Notes -PathType Leaf)) { throw 'Missing ZIP or notes' }
if (git -C $PSScriptRoot status --porcelain --untracked-files=no) { throw 'Commit tracked changes first' }
$remote = gh api "repos/$central/commits/main" --jq .sha
if ($LASTEXITCODE -or $sha -ne $remote) { throw 'Publish from the pushed main commit' }
$title = "$prefix Toolkit Launcher $Version"
gh release create $tag $Zip --repo $central --target $sha --title $title --notes-file $Notes --latest=false
if ($LASTEXITCODE) { throw "Release failed. Channel unchanged." }
Write-Output "Verify the ZIP before updating version.txt and both README links."
