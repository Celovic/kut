@echo off
chcp 65001 >nul
REM USB ile bagli telefona APK kurar (telefonda USB hata ayiklama acik olmali)
set ADB=C:\Program Files\Unity\Hub\Editor\6000.3.26f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe
"%ADB%" devices
"%ADB%" install -r "%~dp0..\Game\Builds\Android\Kut.apk"
pause
