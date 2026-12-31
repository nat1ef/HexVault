@echo off
setlocal
powershell.exe -NoProfile -File "%~dp0Install.ps1"
if errorlevel 1 echo Setup did not finish. Check the message above and see README.md.
pause
