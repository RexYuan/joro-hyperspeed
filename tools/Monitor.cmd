@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "OUT=%TEMP%\JoroMonitor-%RANDOM%-%RANDOM%"
mkdir "%OUT%" || exit /b 1
"%NET%\csc.exe" /nologo /warnaserror /main:MonitorApp /win32icon:assets\joro-hyperspeed.ico /out:"%OUT%\JoroMonitor.exe" /lib:"%NET%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /resource:src\Monitor.xaml,Monitor.xaml src\Receiver.cs src\Monitor.cs
if errorlevel 1 goto failed
"%OUT%\JoroMonitor.exe" "%~1"
set "RESULT=%ERRORLEVEL%"
goto cleanup
:failed
echo Could not build Joro Monitor. Extract all files together on Windows with .NET Framework 4.8.
set "RESULT=1"
if "%~1"=="" pause
:cleanup
if exist "%OUT%\JoroMonitor.exe" del "%OUT%\JoroMonitor.exe"
rmdir "%OUT%"
exit /b %RESULT%
