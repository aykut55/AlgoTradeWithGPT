@echo off
setlocal EnableExtensions DisableDelayedExpansion
title AlgoTrade - Python SingleTrader
set "rc=1"
for %%I in ("%~dp0..\..\..") do set "root=%%~fI"
set "bridge=%root%\codes\AlgoTrade.Bridge\bin\Release\net10.0"
set "runner=python"
python -c "import sys; sys.exit(sys.version_info.major != 3)" >nul 2>&1
if errorlevel 1 (
    py -3 -V >nul 2>&1
    if errorlevel 1 (
        echo Python 3 bulunamadi.
        goto finish
    )
    set "runner=py -3"
)
if not exist "%bridge%\AlgoTrade.Bridge.exe" (
    echo AlgoTrade.Bridge derleniyor...
    dotnet build "%root%\codes\AlgoTrade.Bridge\AlgoTrade.Bridge.csproj" -c Release
    if errorlevel 1 goto finish
)
set "PATH=%bridge%;%PATH%"
set "job="
for /f %%G in ('%runner% -c "import datetime,uuid; print(datetime.datetime.now().isoformat(timespec='seconds').replace(':','')+'_'+uuid.uuid4().hex[:8])"') do set "job=%root%\codes\outputs\bridge\python\%%G"
if not defined job goto finish
mkdir "%job%" || goto finish
pushd "%job%" || goto finish
echo Calisma dizini: "%job%"
%runner% "%~dp0single_trader.py"
set "rc=%errorlevel%"
if "%rc%"=="0" echo Sonuc: "%job%\result.json"
popd
:finish
if not "%rc%"=="0" echo SingleTrader calistirilamadi.
pause
exit /b %rc%
