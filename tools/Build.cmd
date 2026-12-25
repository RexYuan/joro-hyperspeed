@echo off
setlocal
cd /d "%~dp0.." || exit /b 1
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "TARGET=winexe"
if /i "%~1"=="console" set "TARGET=exe"
if not exist build mkdir build
if not exist build exit /b 1
"%NET%\csc.exe" /nologo /warnaserror /out:build\JoroPair.exe src\Pair.cs src\Receiver.cs src\Tests.cs || exit /b 1
build\JoroPair.exe test || exit /b 1
"%NET%\csc.exe" /nologo /warnaserror /target:%TARGET% /main:MonitorApp /win32icon:assets\joro-hyperspeed.ico /out:build\JoroMonitor.exe /lib:"%NET%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /resource:src\Monitor.xaml,Monitor.xaml src\Receiver.cs src\Monitor.cs || exit /b 1
start "" /wait build\JoroMonitor.exe test
if errorlevel 1 exit /b 1
echo Offline checks passed. Both standalone executables are in build.
