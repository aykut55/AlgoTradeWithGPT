@echo off
setlocal EnableExtensions DisableDelayedExpansion
title AlgoTrade - Lua SingleTrader
set "rc=1"
for %%I in ("%~dp0..\..\..") do set "root=%%~fI"
set "project=%root%\codes\AlgoTrade.Bridge"
set "lua=%root%\bin\tools\lua-5.4.7\lua.exe"
if not exist "%lua%" set "lua=lua.exe"
"%lua%" -e "assert(_VERSION >= 'Lua 5.3')" >nul 2>&1
if errorlevel 1 (
    echo Lua 5.3 veya ustu gerekli. lua.exe dosyasini PATH'e ekleyin.
    goto finish
)
echo AlgoTrade.Bridge Release derlemesi kontrol ediliyor...
dotnet build "%project%\AlgoTrade.Bridge.csproj" -c Release -m:1 -v:q -p:NuGetAudit=false
if errorlevel 1 goto finish
set "id="
for /f %%G in ('powershell.exe -NoProfile -Command "Get-Date -Format yyyyMMdd_HHmmss_fffffff"') do set "id=%%G"
if not defined id goto finish
set "job=%root%\codes\outputs\bridge\lua\%id%"
mkdir "%job%" || goto finish
pushd "%job%" || goto finish
echo Calisma dizini: "%job%"
set "PATH=%project%\bin\Release\net10.0;%PATH%"
echo Lua SingleTrader baslatiliyor. Grafik ve raporlar kapali.
"%lua%" "%~dp0single_trader.lua"
set "rc=%errorlevel%"
if "%rc%"=="0" echo Sonuc: "%job%\result.json"
popd
:finish
if not "%rc%"=="0" echo Lua SingleTrader tamamlanamadi.
pause
exit /b %rc%
