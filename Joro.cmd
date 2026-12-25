@echo off
setlocal
cd /d "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" goto missing
set "OUT=%TEMP%\Joro-%RANDOM%-%RANDOM%"
mkdir "%OUT%" || exit /b 1
echo Joro HyperSpeed 0.1.0 - experimental research tool - provided as-is, unmaintained
if /i "%~1"=="test" goto test
"%CSC%" /nologo /warnaserror /out:"%OUT%\Joro.exe" src\Receiver.cs
if errorlevel 1 goto failed
if /i "%~1"=="status" goto status
if /i "%~1"=="battery" goto battery
if /i "%~1"=="info" goto info
if not "%~1"=="" goto failed
"%OUT%\Joro.exe" pair
set "RESULT=%ERRORLEVEL%"
pause
goto cleanup
:info
"%OUT%\Joro.exe" info
set "RESULT=%ERRORLEVEL%"
goto cleanup
:battery
"%OUT%\Joro.exe" battery
set "RESULT=%ERRORLEVEL%"
goto cleanup
:status
"%OUT%\Joro.exe" status
set "RESULT=%ERRORLEVEL%"
goto cleanup
:test
"%CSC%" /nologo /warnaserror /main:Tests /out:"%OUT%\Joro.exe" src\Receiver.cs src\Tests.cs
if errorlevel 1 goto failed
"%OUT%\Joro.exe"
set "RESULT=%ERRORLEVEL%"
goto cleanup
:failed
echo Could not start. Extract all files first. See README.md.
set "RESULT=1"
pause
:cleanup
if exist "%OUT%\Joro.exe" del /q "%OUT%\Joro.exe"
rmdir "%OUT%"
exit /b %RESULT%
:missing
echo Windows .NET Framework 4.x compiler unavailable. See README.md.
pause
exit /b 1
