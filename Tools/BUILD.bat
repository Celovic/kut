@echo off
chcp 65001 >nul
REM KUT - tek tikla Android test build'i. Bu dosyaya cift tikla.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1" %*
pause
