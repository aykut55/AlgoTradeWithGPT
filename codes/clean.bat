@echo off
setlocal EnableExtensions

rem Start from the script directory and walk upwards until .gitignore is found.
set "SEARCH_DIR=%~dp0"

:find_repo_root
if exist "%SEARCH_DIR%.gitignore" (
    set "REPO_ROOT=%SEARCH_DIR%"
    goto repo_root_found
)

for %%I in ("%SEARCH_DIR%..") do set "PARENT_DIR=%%~fI\"
if /I "%PARENT_DIR%"=="%SEARCH_DIR%" goto repo_root_not_found
set "SEARCH_DIR=%PARENT_DIR%"
goto find_repo_root

:repo_root_not_found
set "REPO_ROOT="

:repo_root_found
set "CLEAN_DIR=%~dp0"
powershell.exe -NoLogo -NoProfile -NonInteractive -Command ^
  "$ErrorActionPreference = 'Stop';" ^
  "$log = Join-Path $env:CLEAN_DIR 'clean.log';" ^
  "$link = [IO.FileAttributes]::ReparsePoint;" ^
  "if ((Test-Path -LiteralPath $log) -and ((Get-Item -LiteralPath $log -Force).Attributes -band $link)) { throw 'Invalid log link' }" ^
  "$failed = $false;" ^
  ". { try {" ^
  "  Write-Output ('AlgoTrade cleanup - ' + (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'));" ^
  "  if (!$env:REPO_ROOT) { throw 'Missing .gitignore. Nothing removed.' }" ^
  "  $root = [IO.Path]::GetFullPath($env:REPO_ROOT);" ^
  "  if ($root -eq [IO.Path]::GetPathRoot($root)) { throw 'Refusing to clean a drive root.' }" ^
  "  Write-Output ('Repository: ' + $root);" ^
  "  $directoryNames = @('bin','obj','TestResults','__pycache__','.tmp','.temp');" ^
  "  $errorsByPath = @{}; $blocked = @{};" ^
  "  function Find-Targets($dir, $platform = $false) {" ^
  "    $base = $dir.TrimEnd('\');" ^
  "    $top = $base -in $root.TrimEnd('\'),$env:CLEAN_DIR.TrimEnd('\');" ^
  "    try { $items = @(Get-ChildItem -LiteralPath $dir -Force) }" ^
  "    catch { $errorsByPath[$dir] = $_.Exception.Message; return }" ^
  "    $project = $top -or ($items.Name -like '*.*proj');" ^
  "    foreach ($item in $items) {" ^
  "      if ($item.Name -in '.git','.venv' -or ($item.Attributes -band $link)) { continue }" ^
  "      if (!$item.PSIsContainer) {" ^
  "        if ($item.Extension -in '.pyc','.pyo') { $item.FullName }" ^
  "        continue;" ^
  "      }" ^
  "      if ($item.Name -in $directoryNames -or ($top -and $item.Name -in '.vs','artifacts') -or (($project -or $platform) -and $item.Name -in 'Debug','Release','artifacts')) { $item.FullName }" ^
  "      else { Find-Targets $item.FullName ($project -and $item.Name -in 'x64','x86') }" ^
  "    }" ^
  "  }" ^
  "  function Check-Tree($dir) {" ^
  "    foreach ($item in (Get-ChildItem -LiteralPath $dir -Force)) {" ^
  "      if ($item.Name -in '.git','.venv' -or ($item.Attributes -band $link)) { throw ('Protected entry: ' + $item.FullName) }" ^
  "      if ($item.PSIsContainer) { Check-Tree $item.FullName }" ^
  "    }" ^
  "  }" ^
  "  $targets = @(Find-Targets $root);" ^
  "  $removed = 0;" ^
  "  for ($attempt = 1; $attempt -le 2; $attempt++) {" ^
  "    foreach ($target in $targets) {" ^
  "      try {" ^
  "      $resolved = [IO.Path]::GetFullPath($target);" ^
  "      if (!$resolved.StartsWith($root,[StringComparison]::OrdinalIgnoreCase)) { throw ('Unsafe path: ' + $resolved) }" ^
  "      $item = Get-Item -LiteralPath $resolved -Force;" ^
  "      if ($item.Attributes -band $link) { throw ('Link: ' + $resolved) }" ^
  "      if ($item.PSIsContainer) { Check-Tree $resolved }" ^
  "      Remove-Item -LiteralPath $resolved -Recurse -Force;" ^
  "      Write-Output ('[OK] ' + $resolved);" ^
  "      $removed++;" ^
  "      } catch {" ^
  "        $errorsByPath[$target] = $_.Exception.Message;" ^
  "        if ($_.TargetObject -is [IO.FileSystemInfo]) { $blocked[$target] = $_.TargetObject.FullName }" ^
  "        Write-Output ('[FAIL] ' + $target + ' - ' + $errorsByPath[$target]);" ^
  "      }" ^
  "    }" ^
  "    Write-Output 'Checking for regenerated outputs in 4 seconds...';" ^
  "    Start-Sleep -Seconds 4;" ^
  "    $targets = @(Find-Targets $root | Where-Object { !$errorsByPath.ContainsKey($_) });" ^
  "    if (!$targets.Count) { break }" ^
  "    if ($attempt -eq 2) {" ^
  "      foreach ($path in $targets) { $errorsByPath[$path] = 'Regenerated after retry' }" ^
  "      break;" ^
  "    }" ^
  "    Write-Output 'Outputs reappeared. Retrying once...';" ^
  "  }" ^
  "  $failed = $errorsByPath.Count -gt 0;" ^
  "  Write-Output '============= OZET =============';" ^
  "  Write-Output ('Silinen: ' + $removed + ' | Silinemeyen: ' + $errorsByPath.Count);" ^
  "  if ($failed) { Write-Output 'Silinemeyen dosya ve klasorler:' }" ^
  "  foreach ($path in ($errorsByPath.Keys | Sort-Object)) {" ^
  "    if ($blocked[$path]) { Write-Output ('[FAIL] ' + $blocked[$path]) }" ^
  "    else { Write-Output ('[FAIL] ' + $path + ' - ' + $errorsByPath[$path]) }" ^
  "  }" ^
  "} catch { $failed = $true; Write-Output ('[FAIL] ' + $_.Exception.Message) }" ^
  "Write-Output 'Kapatmak icin bir tusa basin...';" ^
  "} | Tee-Object -LiteralPath $log | ForEach-Object {" ^
  "  if ($_.StartsWith('[OK]')) { Write-Host '[OK]' -ForegroundColor Green -NoNewline; Write-Host $_.Substring(4) }" ^
  "  elseif ($_.StartsWith('[FAIL]')) { Write-Host '[FAIL]' -ForegroundColor Red -NoNewline; Write-Host $_.Substring(6) }" ^
  "  else { Write-Host $_ }" ^
  "};" ^
  "if ($failed) { exit 1 }"
set "CLEAN_EXIT=%errorlevel%"
pause >nul
exit /b %CLEAN_EXIT%
