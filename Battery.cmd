@echo off
setlocal
call "%~dp0Joro.cmd" battery
set "RESULT=%ERRORLEVEL%"
pause
exit /b %RESULT%
