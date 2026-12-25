@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "OUT=%TEMP%\JoroTiming-%RANDOM%-%RANDOM%"
mkdir "%OUT%" || exit /b 1
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /warnaserror /out:"%OUT%\Timing.exe" src\Timing.cs src\UsbInterval.cs
if errorlevel 1 exit /b 1
"%OUT%\Timing.exe" "%~1"
set "RESULT=%ERRORLEVEL%"
del "%OUT%\Timing.exe"
rmdir "%OUT%"
exit /b %RESULT%
