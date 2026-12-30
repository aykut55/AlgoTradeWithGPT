@echo off
setlocal EnableExtensions DisableDelayedExpansion
title AlgoTrade - C++ SingleTrader
set "rc=1"
for %%I in ("%~dp0..\..\..") do set "root=%%~fI"
set "project=%root%\codes\AlgoTrade.Bridge"
set "ALGOTRADE_BRIDGE_EXE=%project%\bin\Release\net10.0\AlgoTrade.Bridge.exe"
where g++ >nul 2>&1
if errorlevel 1 (
    echo g++ bulunamadi. MinGW-w64 bin dizinini PATH'e ekleyin.
    goto finish
)
echo AlgoTrade.Bridge Release derlemesi kontrol ediliyor...
dotnet build "%project%\AlgoTrade.Bridge.csproj" -c Release -m:1 -v:q -p:NuGetAudit=false
if errorlevel 1 goto finish
set "id="
for /f %%G in ('powershell.exe -NoProfile -Command "Get-Date -Format yyyyMMdd_HHmmss_fffffff"') do set "id=%%G"
if not defined id goto finish
set "job=%root%\codes\outputs\bridge\cpp\%id%"
mkdir "%job%" || goto finish
pushd "%job%" || goto finish
echo Calisma dizini: "%job%"
echo C++ SingleTrader derleniyor...
g++ -std=c++17 -O2 "%~dp0single_trader.cpp" -o single_trader.exe
if errorlevel 1 (
    popd
    goto finish
)
echo C++ SingleTrader baslatiliyor. Grafik ve raporlar kapali.
".\single_trader.exe"
set "rc=%errorlevel%"
if "%rc%"=="0" echo Sonuc: "%job%\result.json"
popd
:finish
if not "%rc%"=="0" echo C++ SingleTrader tamamlanamadi.
pause
exit /b %rc%
