@echo off
setlocal
cd /d "%~dp0"
set EXE=bin\Release\net8.0-windows\win-x64\publish\Gromit-MPX.exe
if not exist "%EXE%" (
  call build-windows.bat
  if errorlevel 1 exit /b 1
)
start "" "%EXE%" %*