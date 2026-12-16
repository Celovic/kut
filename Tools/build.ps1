# KUT build betigi: git pull -> Unity Android APK -> sonuc dosyasi -> sonucu GitHub'a gonder
param([switch]$Release)
$ErrorActionPreference = "Continue"
$Root   = Split-Path $PSScriptRoot -Parent
$Game   = Join-Path $Root "Game"
$Out    = Join-Path $Root "BuildResults"
$UnityVer = "6000.3.26f1"
$Unity  = "C:\Program Files\Unity\Hub\Editor\$UnityVer\Editor\Unity.exe"
New-Item -ItemType Directory -Force $Out | Out-Null
$Log    = Join-Path $Out "unity-build.log"
$Sonuc  = Join-Path $Out "build-sonuc.txt"
$t0 = Get-Date

function Yaz($m) { Write-Host $m; Add-Content -Path $Sonuc -Value $m -Encoding utf8 }
Set-Content -Path $Sonuc -Value "KUT build - $($t0.ToString('yyyy-MM-dd HH:mm')) - $env:COMPUTERNAME" -Encoding utf8

if (-not (Test-Path $Unity)) { Yaz "HATA: Unity $UnityVer bulunamadi: $Unity  (KURULUM.md'ye bak)"; Yaz "BITTI"; exit 1 }

Set-Location $Root
Yaz "1) Son kod cekiliyor (git pull)..."
git pull --ff-only 2>&1 | ForEach-Object { Write-Host $_ }
git lfs pull 2>&1 | Out-Null
Yaz ("   Commit: " + (git log -1 --format="%h %s"))

Yaz "2) Unity Android build basladi (ilk sefer uzun surer)..."
$uargs = @("-batchmode","-quit","-projectPath","`"$Game`"","-buildTarget","Android",
          "-executeMethod","Kut.EditorTools.KutBuild.BuildAndroid","-logFile","`"$Log`"")
if (-not $Release) { $uargs += "-development" }
$p = Start-Process -FilePath $Unity -ArgumentList $uargs -Wait -PassThru -NoNewWindow
$sure = [math]::Round(((Get-Date) - $t0).TotalMinutes, 1)

$apk = Join-Path $Game "Builds\Android\Kut.apk"
Yaz "   Cikis kodu: $($p.ExitCode)  Sure: $sure dk"
if ($p.ExitCode -eq 0 -and (Test-Path $apk)) {
    Yaz ("   BASARILI. APK: $apk (" + [math]::Round((Get-Item $apk).Length/1MB,1) + " MB)")
} else {
    Yaz "   BASARISIZ. Hatalar:"
    Select-String -Path $Log -Pattern "error CS","BuildFailed","CommandInvokationFailure","Exception","KUT_BUILD_RESULT" -SimpleMatch |
        Select-Object -First 40 | ForEach-Object { Yaz ("   " + $_.Line.Trim()) }
}
Select-String -Path $Log -Pattern "KUT_BUILD_RESULT" -SimpleMatch | ForEach-Object { Yaz ("   " + $_.Line.Trim()) }

# Log'un son 400 satirini sakla (Claude okusun), tam log'u commitleme
Get-Content $Log -Tail 400 | Set-Content (Join-Path $Out "unity-build-tail.log") -Encoding utf8
Yaz "BITTI"

Yaz "3) Sonuc GitHub'a gonderiliyor..."
git add "BuildResults/build-sonuc.txt" "BuildResults/unity-build-tail.log" 2>&1 | Out-Null
git commit -m "Build sonucu: $env:COMPUTERNAME $($t0.ToString('yyyy-MM-dd HH:mm'))" 2>&1 | Out-Null
git pull --rebase 2>&1 | Out-Null
git push 2>&1 | ForEach-Object { Write-Host $_ }
Write-Host ""
Write-Host "APK: $apk  -> telefona kopyalayip kur (ya da USB ile: TELEFONA_KUR.bat)"
