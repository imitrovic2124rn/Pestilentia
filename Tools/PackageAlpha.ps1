param([string]$Source = "Builds/Alpha/Player", [string]$Destination = "Builds/Alpha/PESTILENTIA-0.1.0-alpha-Windows")
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    if (Test-Path -LiteralPath $Destination) { throw "Choose an unused output directory." }
    foreach ($name in "PESTILENTIA.exe","PESTILENTIA_Data","UnityPlayer.dll","MonoBleedingEdge") {
        if (!(Test-Path -LiteralPath (Join-Path $Source $name))) { throw "Missing $name" }
    }
    $output = New-Item -ItemType Directory -Path $Destination
    Get-ChildItem -LiteralPath $Source | Where-Object { $_.Name -notmatch 'DoNotShip|BackUp|\.pdb$|\.log$|\.sav$' } |
        ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $output.FullName -Recurse }
    Copy-Item -LiteralPath "Documentation/PLAYER_README.md" -Destination (Join-Path $output.FullName "README.md")
    foreach ($doc in "CONTROLS","KNOWN_ISSUES","RELEASE_NOTES","THIRD_PARTY_NOTICES") {
        Copy-Item -LiteralPath "Documentation/$doc.md" -Destination $output.FullName
    }
    $notices = New-Item -ItemType Directory -Path (Join-Path $output.FullName "Notices")
    $lock = (Get-Content Packages/packages-lock.json -Raw | ConvertFrom-Json).dependencies
    Get-ChildItem Library/PackageCache -Directory | ForEach-Object {
        $pkg = Get-Content (Join-Path $_.FullName "package.json") -Raw | ConvertFrom-Json
        if ($pkg.version -eq $lock.($pkg.name).version) {
            Get-ChildItem -LiteralPath $_.FullName -File | Where-Object { $_.Name -match '^(license|third\s*party\s*notices)(\.(txt|md))?$' } |
                ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $notices.FullName ($pkg.name+"-"+$_.Name)) }
        }
    }
    Set-Content -LiteralPath (Join-Path $output.FullName "VERSION.txt") -Value "PESTILENTIA 0.1.0-alpha | Windows x64 | Unity 6000.7.1f1 | Checkpoint 1 | Layout 1 | BALANCED configuration snapshot"
    Set-Content -LiteralPath (Join-Path $output.FullName "CREDITS.txt") -Value "PESTILENTIA project | Original design, programming, procedural models, textures, synthesized effects and score | Unity 6 URP | See THIRD_PARTY_NOTICES.md"
    Write-Output $output.FullName
} finally { Pop-Location }
