@echo off
setlocal
cd /d "%~dp0"

where dotnet >nul 2>nul
if errorlevel 1 (
  echo .NET 8 SDK was not found.
  echo Install the .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)

echo Building Gromit-MPX for Windows x64...
dotnet publish GromitMPX.Windows.csproj -c Release -r win-x64 --self-contained true ^
  /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true ^
  /p:EnableCompressionInSingleFile=true
if errorlevel 1 (
  echo Build failed. See the messages above.
  pause
  exit /b 1
)

echo.
echo Build complete:
echo %~dp0bin\Release\net8.0-windows\win-x64\publish\Gromit-MPX.exe
pause