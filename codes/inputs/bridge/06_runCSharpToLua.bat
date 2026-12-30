@echo off
setlocal
title AlgoTrade - C# to Lua
powershell.exe -NoProfile -File "%~dp0runTradeStats.ps1" lua
set "rc=%errorlevel%"
if not "%rc%"=="0" echo Deneme tamamlanamadi.
pause
exit /b %rc%
