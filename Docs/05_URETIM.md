# KUT — Üretim Planı ve Yol Haritası (v0.2)

> v0.3 (16.12.2026): Ekip **sen + ben**, **sıfır bütçe**, yalnızca Android, yalnızca Türkçe, ücretsiz indirme (reklam/satın alma ileride), 18+ vahşet, test cihazı Helio G99, kodlama burada / build güçlü bilgisayarda kararlarına göre güncellendi.

## 1. Gerçekçilik kontrolü

GoW2'yi büyük bir AAA stüdyo ekibi yaptı: ~10 saatlik içerik, onlarca düşman ve boss, orkestra, hareket yakalama. Biz bunu **sen + ben, sıfır bütçeyle** yapacağız. Varlıkların hepsi ücretsiz ve ticari kullanıma açık kaynaklardan gelecek. Strateji şu:

1. **Kapsamı böl:** Tam oyunu üç perdede çıkar. İlk yayın Perde I (Önsöz + 3 bölüm, ~3–4 saat).
2. **Kaliteyi ölçekle değil yoğunlukla ver:** Az ama parlak sahneler.
3. **Sanat yönetimi zayıf varlığı saklar:** Güçlü ışık, sis, ateş, renk düzenleme. Önsöz bir **güneş tutulması** sırasında, Tamu ise karanlıkta geçiyor. Karanlık, dramatik sahneler hem sinematik görünür hem de ücretsiz varlıkların eksiklerini gizler (üstelik telefonda daha ucuzdur).
4. **Önce eğlenceyi kanıtla:** Dövüş yer tutucu modellerle telefonda eğlenceli olmadan sanat işine girmiyoruz.
5. **Otomasyon:** Tekrarlı işleri (Blender'da LOD, ölçek, dışa aktarma; Unity'de içe aktarma ayarları, sahne kurulumu) ben scriptlerle yaparım.

## 2. Kim ne yapar?

| İş | Ben (Claude) | Sen | Ücretsiz kaynak / araç |
|---|---|---|---|
| Oyun kodu, sistemler, editör araçları | ✔ Tamamı | Test, geri bildirim | — |
| Shader, render ayarı, optimizasyon | ✔ | Telefonda test, ekran kaydı | — |
| Hikâye, diyalog, metinler | ✔ | Onay | — |
| Seviye tasarımı (graybox) | ✔ (editör scriptleriyle) | His testi, düzenleme | — |
| İnsan karakterler (Bars, Tolun, Ay Ece) | Blender scriptleri (ölçek, LOD, rig hazırlığı) | Seçim, basit düzenleme | MakeHuman (çıktıları CC0) + Blender + Mixamo rig |
| Canavarlar ve boss'lar | Blender scriptleri, entegrasyon | Seçim | Ücretsiz Asset Store/Fab paketleri, Sketchfab CC0/CC-BY, AI 3D araçlarının ücretsiz katmanları (lisans kontrolüyle) |
| Animasyon | IK, prosedürel hareket, animasyon olayları, birleştirme | İstersen kendi hareketlerini telefonla kaydetmek | Mixamo (oyunlarda ücretsiz kullanılabilir), ücretsiz Asset Store animasyon paketleri |
| Ortam | Modüler kurulum, ışık pişirme, optimizasyon | Sahne düzenleme | Poly Haven ve ambientCG (CC0 doku/HDRI/model), ücretsiz Asset Store/Fab paketleri |
| Ses efektleri | Seçim ve entegrasyon | — | Sonniss GDC paketleri (telifsiz), Freesound (CC0/CC-BY) |
| Müzik | Entegrasyon, dinamik müzik sistemi | Gönüllü müzisyen bulmak (isteğe bağlı) | CC0/CC-BY epik parçalar; mümkünse kopuz, dombra, kam davulu kaydeden gönüllü müzisyen |
| Seslendirme | Senaryo, kayıt rehberi, entegrasyon | Sen + arkadaşlar / gönüllü seslendirme toplulukları | Prototipte Türkçe TTS (lisans kontrolüyle) |

### Lisans kuralı
- Oyun şimdilik ücretsiz olsa da ileride reklam ve satın alma eklenecek. Bu yüzden **yalnızca ticari kullanıma izin veren** lisanslar kullanılacak: CC0, CC-BY (jenerikte isim), Mixamo, Asset Store lisansı. "Ticari olmayan" (NC) lisanslı hiçbir şey oyuna girmeyecek.
- Her varlığın kaynağı ve lisansı `Docs/LISANSLAR.md` dosyasına kaydedilecek.

### Yapay zekâ araçları hakkında dürüst not
- **AI 3D üreticiler** (Meshy, Tripo vb.) prop ve yan düşmanlarda hızlandırır, ama ücretsiz katmanların çıktı lisansı kısıtlı olabilir (atıf zorunluluğu, halka açık lisans vb.). Her araç için kullanmadan önce kontrol edeceğiz. Bilgisayarında NVIDIA ekran kartı olmadığı için bu araçları yerelde çalıştıramayız; bulut sürümleri gerekir.
- **AI müzik ve ses:** Ücretsiz katmanlar çoğunlukla ticari olmayan kullanımla sınırlı ve sahiplik belirsiz. Son ürün için riskli.

## 3. Fazlar ve kilometre taşları

> Süreler kaba tahmin. Sıfır bütçede asıl belirleyici, sanat varlıklarını bulma ve uyarlama temposu.

### Faz 0 — Teknik deneme (2–3 hafta)
- Unity projesi: URP mobil ayarları, kademe sistemi, performans HUD'u, build otomasyonu.
- **Performans denemesi:** Graybox arena + kahraman + 10 düşman (yer tutucu) + pişirilmiş ışık.
- **Çıktı:** Senin Redmi Note 13 Pro'nda *ölçülmüş* bütçeler (04_TEKNIK'teki tahminleri gerçek verilerle değiştiririz).

### Faz 1 — Çekirdek dövüş prototipi (4–6 hafta)
- Oyuncu kontrolcüsü, saldırı verisi sistemi, hitbox/hitstop, 3 düşman türü, saldırı bileti sistemi, dokunmatik + gamepad, yönetmen kamerası.
- **Kabul ölçütü:** "Telefonda 10 dakika oynayınca eğlenceli mi?" Sen test edip onaylarsın.

### Faz 2 — Dikey dilim: Önsöz (4–6 ay)
- Son kalite: Ötüken kalesi, Bars modeli, 3 düşman, Evren boss'u, 1 bulmaca, **açılış sinematiği** (2–3 dk video), Türkçe seslendirme.
- Açılış sinematiği önce **animatik** (çizim + anlatıcı sesi) olarak yapılır, asıl sinematik varlıklar hazır olunca render edilir.
- **Kabul ölçütü:** Senin telefonunda (Helio G99) 30 dk ısı testi geçer; ~28 dk akıcı oynanış; tanıtım videosu çekilebilir kalite.

### Faz 3 — Perde I üretimi (8–12 ay)
- Bölüm 1–3 → kapalı test → **ilk yayın: "KUT — Perde I: Yer"** (Google Play, yalnızca Türkiye, ücretsiz).

### Faz 4 — Perde II: Tamu (güncelleme)
### Faz 5 — Perde III: Gök (güncelleme) + Yeni Oyun+, Kızagan'ın Sınavları

## 4. Kaçınılmaz masraflar

| Kalem | Tutar | Not |
|---|---|---|
| Google Play geliştirici hesabı | 25 $ (tek seferlik) | Play Store'da yayın için şart |
| Diğer her şey | 0 | Ücretsiz araç ve varlıklar |

**Yayın şartı:** Google Play, yeni kişisel geliştirici hesaplarından yayından önce belirli sayıda test kullanıcısıyla belirli bir süre kapalı test istiyor (bilinen kural: 12 test kullanıcısı, 14 gün; yayına yakın güncelini kontrol edeceğiz). Test ekibini (arkadaşlar, aile, topluluk) şimdiden düşünmek iyi olur.

## 5. Riskler ve önlemler

| Risk | Etki | Önlem |
|---|---|---|
| Kapsam şişmesi | Proje bitmez | Bölümlü çıkış; dikey dilim onaylanmadan üretime geçilmez |
| Sıfır bütçede sanat varlığı | Görsel tutarsızlık, gecikme | Karanlık ve atmosferik sanat yönetimi, stil rehberi, Blender otomasyonu, erken varlık listesi |
| **Geliştirme bilgisayarı zayıf** (2 çekirdek, tümleşik grafik, ~40 GB boş alan) | Uzun build ve ışık pişirme, disk dolması | Kodlama burada; build, ışık pişirme ve video render güçlü bilgisayarda (GitHub üzerinden) ya da bulutta; disk temizliği (bkz. 04_TEKNIK §12) |
| **Tek test cihazı taban kademede** (Helio G99) | Orta/yüksek görselliği telefonda göremeyiz | Bütçe hesabı + Firebase Test Lab'ın ücretsiz kotasıyla üst segment cihaz testleri + fırsat olursa ödünç cihaz |
| **18+ içerik ve mağaza** | Mağaza görselleri politikaya takılabilir | Mağaza görselleri ve tanıtım videosu ölçülü; Play içerik anketi doğru doldurulur; ileride reklam eklenince reklam ağlarında içerik sınıfı ayarlanır |
| Isınma / performans | Kötü yorumlar | Faz 0'da ölçüm, her kilometre taşında ısı testi, kademe sistemi |
| Dokunmatik kontrol karmaşası | Oyuncu kaybı | Erken kullanıcı testi, kombo yardımı, gamepad desteği |
| GoW'a fazla benzerlik (telif) | Hukuki risk | Özgün karakter, isim ve silah tasarımı; hiçbir GoW varlığı, sesi veya logosu kullanılmaz |
| Kültürel yanlışlık | Topluluk tepkisi | Kaynak listesi; mümkünse gönüllü bir Türkolog/halkbilimciden görüş |
| Depo boyutu (Git LFS kotası) | Ek maliyet | Büyük kaynak dosyalar (ham ses, render) depo dışında tutulur; LFS kullanımı izlenir |
| Motivasyon kaybı | Proje durur | Her 2 haftada telefonda oynanabilir APK; ilerleme görünür |

## 6. Birlikte çalışma akışımız

1. Ben kodu bu bilgisayarda yazarım → GitHub'daki özel `kut` deposuna gönderilir.
2. Güçlü bilgisayarda pull + `BuildAndroid` ile APK üretilir (küçük kod denemeleri bu bilgisayardan Patch and Run ile de yapılabilir).
3. Sen telefonda test edersin → ekran kaydı / performans HUD görüntüsü / yorum gönderirsin.
4. Ben düzeltirim; kararları 00_OZET'e işleriz.

Belgeler bu klasörde (`kut/Docs`) yaşar ve her fazda güncellenir.

## 7. Faz 0 — görev listesi (durum: 2026-12-17)

1. ✅ **Disk alanı:** VS 2022 kaldırıldı, kullanıcı ek temizlik yaptı (C: ~53 GB boş). Diğer kalemler kullanıcı kararında.
2. ✅ **Build bilgisayarı:** Güçlü bilgisayar kullanılacak (boş disk 150 GB'tan az; başlangıç için 40–50 GB yeter). Kurulum: `Tools/KURULUM.md`.
3. ⏸ **Blender:** İlk model işlerine geçince kurulacak.
4. ✅ Unity projesi `Game/` (6000.3.26f1, URP mobil şablonu) + GitHub `Celovic/kut` (özel, LFS).
5. ✅ Kalite profilleri: Düşük/Orta/Yüksek, çalışma anında URP kopyasına uygulanır (`TierProfile.cs`). Ultra sonra.
6. ✅ Cihaz kademe tespiti: GPU adı + RAM (`DeviceTier.cs`). Kısa benchmark: ilk ölçümlerden sonra gerekirse.
7. ✅ Performans HUD'u + CSV kaydı (`PerfMonitor.cs`; 3 parmak dokunuş aç/kapa; `persistentDataPath/perf/`).
8. ✅ Yük testi sahnesi `StressTest.unity`: kademeye göre 8/12/20 düşman, sürekli kesme/koparma, kan + kan izi havuzu. (Yalnızca ölçüm içindir; görsel kalite göstergesi değildir.)
9. ✅ ADPF ısı tahmini: Paket yerine doğrudan `PowerManager.getThermalHeadroom` + `getCurrentThermalStatus` (JNI, `AndroidThermal.cs`); çözünürlük ayarı tahmine göre erken düşer.
10. ✅ Build scripti `Tools/BUILD.bat` → `BuildResults/build-sonuc.txt` GitHub'a döner; `TELEFONA_KUR.bat`. Patch and Run: sonra.
11. ⏳ **Kullanıcıda:** Güçlü bilgisayarda kurulum + ilk APK → Helio G99'da 30 dk ısı testi → CSV'yi gönder → bütçeleri gerçek verilerle güncelle.
