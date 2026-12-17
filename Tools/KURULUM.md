# KUT — Build bilgisayarı kurulum listesi

Bu liste **güçlü (build) bilgisayar** içindir. Bir kere yapılır.

## Gereken boş disk
- Başlangıç: **40–50 GB** (Unity ~15 GB, proje + önbellek ~15–20 GB, Android araçları ~5 GB)
- Proje büyüdükçe artar; dolarsa harici disk ya da temizlik.

## 1. Git + Git LFS
1. https://git-scm.com/download/win → indir, kur (varsayılan ayarlar). Git LFS içinde gelir.
2. Komut satırında bir kere çalıştır:
   ```
   git lfs install
   ```

## 2. Unity Hub + Unity 6000.3.26f1
1. https://unity.com/download → **Unity Hub**'ı kur, Unity hesabınla giriş yap (ücretsiz Personal lisans).
2. Hub → **Installs → Install Editor → Archive** sekmesinden **6000.3.26f1** sürümünü seç
   (bulamazsan: https://unity.com/releases/editor/archive adresinden aynı sürümün "Unity Hub" düğmesi).
3. Modüller ekranında şunları işaretle:
   - ✅ **Android Build Support**
     - ✅ OpenJDK
     - ✅ Android SDK & NDK Tools
   - (Visual Studio işaretleme; gerek yok)
4. Kurulum yolunu **değiştirme** (C:\Program Files\Unity\Hub\Editor\6000.3.26f1). Build betiği bu yolu kullanır.

## 3. Projeyi indir (bir kere)
Depo **özel (private)** kalır; herkese açmaya gerek yok. Git for Windows ile gelen
"Git Credential Manager" ilk `git clone`'da tarayıcıda GitHub giriş sayfası açar:
```
cd C:\
git clone https://github.com/Celovic/kut.git
```
1. Açılan pencerede **"Sign in with your browser"** seç.
2. Tarayıcıda Celovic hesabıyla giriş yap → **Authorize** (Git Credential Manager).
3. Giriş bir kere yapılır; sonraki `git pull` / `git push` şifresiz çalışır.

Pencere açılmazsa: `git config --global credential.helper manager` çalıştırıp tekrar dene.

## 4. Her build'de
1. `C:\kut\Tools\BUILD.bat` dosyasına **çift tıkla**.
2. Betik: son kodu çeker → APK üretir → sonucu GitHub'a gönderir (Claude okur).
3. İlk build uzun sürer (shader ve kütüphaneler hazırlanır); sonrakiler hızlanır.
4. APK: `C:\kut\Game\Builds\Android\Kut.apk`
   - Telefona kopyalayıp kur, **ya da** USB ile bağlayıp `TELEFONA_KUR.bat`'a çift tıkla
     (telefonda Ayarlar → Ek ayarlar → Geliştirici seçenekleri → **USB hata ayıklama** açık olmalı).

## Notlar
- Build sürerken projeyi Unity'de açma (proje kilitlenir).
- Varsayılan build **development**'tır (performans ölçümü açık). Yayın build'i: `BUILD.bat -Release`.
