Bu bilgisayarı KUT oyun projesinin Android build bilgisayarı olarak hazırla.
Proje GitHub deposu: https://github.com/Celovic/kut
Kurulum talimatları bu mesajın ekindeki KURULUM.md dosyasında; adım adım uygula.

Sıra:
1. Git for Windows (Git LFS ve Git Credential Manager dahil) kur; `git lfs install` çalıştır.
2. Unity Hub kur. Unity 6000.3.26f1'i şu modüllerle kur: Android Build Support + OpenJDK + Android SDK & NDK Tools.
   Kurulum yolu varsayılan kalsın: C:\Program Files\Unity\Hub\Editor\6000.3.26f1
   (Mümkünse Unity Hub komut satırı ile: "Unity Hub.exe" -- --headless install --version 6000.3.26f1
    ve ardından install-modules ile android, android-sdk-ndk-tools, android-open-jdk modülleri.)
3. C:\ içine klonla:  git clone https://github.com/Celovic/kut.git
   GitHub giriş penceresi açılınca beni bekle (tarayıcıdan ben giriş yapacağım).
   Depo herkese açık olsa bile build sonucunu GitHub a göndermek (push) için bu giriş gerekir.
4. C:\kut\Tools\BUILD.bat çalıştır (ilk build uzun sürer, arka planda bekle; Unity projesini bu sırada açma).
5. Bitince C:\kut\BuildResults\build-sonuc.txt içeriğini bana özetle; APK yolu ve boyutunu söyle.
   Betik sonucu GitHub'a otomatik gönderir; push başarısız olursa bana söyle.

Kurallar:
- Unity hesabı girişi, GitHub girişi ve Windows yönetici onayı gereken yerlerde dur ve beni bekle.
- Diskte hiçbir şeyi silme; boş alan 40 GB'ın altındaysa önce bana sor.
- Projedeki kodu değiştirme; sadece kurulum ve build yap. Build hatası olursa düzeltmeye çalışma,
  hatayı build-sonuc.txt ile birlikte bana bildir (kodu ana bilgisayardaki Claude düzeltecek).
