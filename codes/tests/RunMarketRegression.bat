@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "ALGOTRADE_REGRESSION_RESULTS=%CD%\..\outputs\regression"
dotnet test "AlgoTrade.Tests\AlgoTrade.Tests.csproj" -m:1 -c Release --filter "TestCategory=RealDataRegression" --logger "trx;LogFilePrefix=MarketRegression" --results-directory "..\outputs\regression"
set "result=%errorlevel%"
echo.
echo Raporlar: %CD%\..\outputs\regression
if "%result%"=="0" (echo Regresyon testleri basarili.) else (echo Regresyon testlerini kontrol edin.)
popd
pause
exit /b %result%
