# Run on the connected machine after changing PackageReference versions.
[CmdletBinding()]
param([string]$Source = 'https://api.nuget.org/v3/index.json')

$ErrorActionPreference = 'Stop'
$solution = Join-Path $PSScriptRoot 'AlgoTrade.sln'
$feed = Join-Path $PSScriptRoot 'external\NuGet'
[void][IO.Directory]::CreateDirectory($feed)

# An explicit source is used only for this refresh, never for normal builds.
dotnet restore $solution --source $Source --force-evaluate -m:1
if ($LASTEXITCODE -ne 0) { throw 'Solution restore failed.' }

$packages = @{}
$projects = Select-String -LiteralPath $solution -Pattern '^Project\("[^"]+"\) = "[^"]+", "([^"]+\.csproj)"'
if (!$projects) { throw 'No projects found in AlgoTrade.sln.' }
foreach ($project in $projects) {
    $projectFile = Join-Path $PSScriptRoot $project.Matches[0].Groups[1].Value
    $assetsFile = Join-Path (Split-Path -Parent $projectFile) 'obj\project.assets.json'
    $assets = Get-Content -LiteralPath $assetsFile -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($library in $assets.libraries.PSObject.Properties) {
        $entry = $library.Value
        if ($entry.type -ne 'package') { continue }
        $name = $entry.path.Replace('/', '.') + '.nupkg'
        if ($packages.ContainsKey($name)) {
            if ($packages[$name].Hash -cne $entry.sha512) { throw "Conflicting package hashes: $name" }
            continue
        }
        $file = $null
        foreach ($folder in $assets.packageFolders.PSObject.Properties.Name) {
            $candidate = Join-Path (Join-Path $folder $entry.path) $name
            if (Test-Path -LiteralPath $candidate -PathType Leaf) {
                $file = $candidate
                break
            }
        }
        if (!$file) { throw "Missing archive in package cache: $name" }
        $packages[$name] = @{ File = $file; Hash = $entry.sha512 }
    }
}

function Get-ArchiveHash([string]$Path) {
    $stream = [IO.File]::OpenRead($Path)
    $sha = [Security.Cryptography.SHA512]::Create()
    try { [Convert]::ToBase64String($sha.ComputeHash($stream)) }
    finally { $sha.Dispose(); $stream.Dispose() }
}

$added = 0
foreach ($name in $packages.Keys) {
    $item = $packages[$name]
    # NuGet content hashes may exclude signatures. Use the archive checksum for byte comparison.
    $archiveHash = (Get-Content -LiteralPath ($item.File + '.sha512') -Raw).Trim()
    $target = Join-Path $feed $name
    if (!(Test-Path -LiteralPath $target)) {
        if ((Get-ArchiveHash $item.File) -cne $archiveHash) { throw "Cache hash mismatch: $name" }
        [IO.File]::Copy($item.File, $target, $false)
        $added++
    }
    if ((Get-ArchiveHash $target) -cne $archiveHash) { throw "Local package hash mismatch: $name" }
}
$files = Get-ChildItem -LiteralPath $feed -File -Filter '*.nupkg'
foreach ($file in $files) {
    if (!$packages.ContainsKey($file.Name)) { Write-Warning "Unused package retained: $($file.Name)" }
}
$size = ($files | Measure-Object Length -Sum).Sum
Write-Host ("Projects: {0} | Required: {1} | Added: {2} | Total: {3:N2} MiB" -f $projects.Count, $packages.Count, $added, ($size / 1MB))
