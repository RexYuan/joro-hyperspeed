@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
if "%~1"=="test" goto build
if "%~1"=="read" goto build
echo Usage: tools\WiredMode.cmd test or tools\WiredMode.cmd read
exit /b 1
:build
set "OUT=%TEMP%\WiredMode-%RANDOM%-%RANDOM%"
mkdir "%OUT%" || exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /warnaserror /out:"%OUT%\WiredMode.exe" src\WiredMode.cs
if errorlevel 1 goto failed
"%OUT%\WiredMode.exe" "%~1"
set "RESULT=%ERRORLEVEL%"
goto cleanup
:failed
set "RESULT=1"
:cleanup
if exist "%OUT%\WiredMode.exe" del "%OUT%\WiredMode.exe"
rmdir "%OUT%"
exit /b %RESULT%
