@echo off
setlocal
cd /d "%~dp0" || exit /b 1
set "NET=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
set "OUT=%TEMP%\JoroControl-%RANDOM%-%RANDOM%"
mkdir "%OUT%" || exit /b 1
"%NET%\csc.exe" /nologo /warnaserror /main:ControlApp /out:"%OUT%\JoroControl.exe" /lib:"%NET%\WPF" /r:WindowsBase.dll,PresentationCore.dll,PresentationFramework.dll,System.Xaml.dll /resource:Control.xaml,Control.xaml Receiver.cs Control.cs
if errorlevel 1 goto failed
"%OUT%\JoroControl.exe" "%~1"
set "RESULT=%ERRORLEVEL%"
goto cleanup
:failed
echo Could not build Joro Control. Extract all files together on Windows with .NET Framework 4.8.
set "RESULT=1"
if "%~1"=="" pause
:cleanup
if exist "%OUT%\JoroControl.exe" del "%OUT%\JoroControl.exe"
rmdir "%OUT%"
exit /b %RESULT%
