@echo off
title LiveWall - one click setup
cd /d "%~dp0"
dotnet --list-sdks 2>nul | findstr /b "8." >nul
if errorlevel 1 (
  echo Installing .NET 8 SDK, please wait...
  winget install -e --id Microsoft.DotNet.SDK.8 --accept-package-agreements --accept-source-agreements
  set "PATH=%PATH%;%ProgramFiles%\dotnet"
)
taskkill /f /im LiveWall.exe >nul 2>nul
echo Building LiveWall, please wait 1-2 minutes...
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o "%~dp0App" > build.log 2>&1
if errorlevel 1 (
  echo Build failed. Opening build.log - please send it to Claude.
  notepad build.log
  pause
  exit /b 1
)
rmdir /s /q obj 2>nul
rmdir /s /q bin 2>nul
start "" "%~dp0App\LiveWall.exe"
echo Done! LiveWall is running. Next time just open App\LiveWall.exe
timeout /t 5 >nul
