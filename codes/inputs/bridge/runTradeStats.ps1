param([Parameter(Mandatory)][ValidateSet('python','cpp','lua')][string]$Language)
$ErrorActionPreference = 'Stop'
$codes = (Resolve-Path (Join-Path $PSScriptRoot '..\..')).Path
$project = Join-Path $codes 'AlgoTrade.Bridge'
$release = Join-Path $project 'bin\Release\net10.0'
if (!(Test-Path -LiteralPath (Join-Path $release 'AlgoTrade.Bridge.exe'))) {
    dotnet build (Join-Path $project 'AlgoTrade.Bridge.csproj') -c Release -m:1 -v:q
    if ($LASTEXITCODE -ne 0) { throw 'Bridge derlenemedi.' }
}

# Only the isolated profile contains machine-specific program paths.
$runtime = Join-Path (Split-Path $codes) "bin\bridgeExamples\$Language"
New-Item -ItemType Directory -Force -Path $runtime | Out-Null
Copy-Item -Path "$release\*" -Destination $runtime -Recurse -Force
$helper = 'Helpers/BridgeTradeStats.csx'
Copy-Item -LiteralPath (Join-Path $codes "inputs\scripts\runs\$helper") -Destination (Join-Path $runtime "inputs\scripts\runs\$helper") -Force
$arguments = @()
switch ($Language) {
    'python' {
        $exe = (Get-Command python.exe -CommandType Application | Select-Object -First 1).Source
        $arguments = @(Join-Path $PSScriptRoot 'trade_stats.py')
    }
    'cpp' {
        $exe = Join-Path $runtime 'trade_stats.exe'
        g++ -std=c++17 -O2 -static (Join-Path $PSScriptRoot 'trade_stats.cpp') -o $exe
        if ($LASTEXITCODE -ne 0) { throw 'C++ derlenemedi.' }
    }
    'lua' {
        $exe = Join-Path (Split-Path $codes) 'bin\tools\lua-5.4.7\lua.exe'
        if (!(Test-Path -LiteralPath $exe)) {
            $exe = (Get-Command lua.exe -CommandType Application | Select-Object -First 1).Source
        }
        $arguments = @(Join-Path $PSScriptRoot 'trade_stats.lua')
    }
}

function Write-ExampleJson($Path, $Value) {
    $json = ConvertTo-Json -InputObject $Value -Depth 64
    [IO.File]::WriteAllText($Path, $json + [Environment]::NewLine, [Text.UTF8Encoding]::new($false))
}

$configPath = Join-Path $runtime 'inputs\configs\appConfig\AppConfig.json'
$config = Get-Content -LiteralPath $configPath -Raw -Encoding UTF8 | ConvertFrom-Json
$settings = $config.AppSettings
$settings.RunMode = 'Automatic'
$settings.ChartConfig.Enabled = 0
$settings.CSharpBridge.Workflows = @{ tradeStats = $helper }
$settings.CSharpBridge.Programs = @{ $Language = @{ Executable = $exe; Arguments = $arguments } }
Write-ExampleJson $configPath $config

$id = Get-Date -Format 'yyyyMMdd_HHmmss_fffffff'
$job = Join-Path $codes "outputs\bridge\csharp-to-$Language\$id"
New-Item -ItemType Directory -Path $job | Out-Null
$request = [ordered]@{
    version = 1
    requestId = "$Language-$id"
    operation = 'runWorkflow'
    scriptId = 'tradeStats'
    args = @{ language = $Language; pnl = @(120, -40, 80, -20, 0) }
}
Write-ExampleJson (Join-Path $job 'request.json') $request
Push-Location -LiteralPath $job
try {
    & (Join-Path $runtime 'AlgoTrade.Bridge.exe')
    $code = $LASTEXITCODE
    $reply = Get-Content -LiteralPath 'result.json' -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($code -ne 0 -or !$reply.success -or !$reply.result.verified -or $reply.requestId -ne $request.requestId) {
        throw "Dogrulama basarisiz. $($reply.error)"
    }
    Write-Host "Sonuc: $job\result.json"
}
finally { Pop-Location }
