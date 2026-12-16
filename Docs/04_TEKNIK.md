# KUT — Teknik ve Performans Planı (v0.1)

> Buradaki sayılar **başlangıç tahminleri**. Faz 0'da Redmi Note 12 Pro üzerinde ölçüp gerçek değerlerle güncelleyeceğiz.

## 1. Motor seçimi

| Ölçüt | Unity 6.3 LTS + URP | Unreal Engine 5 |
|---|---|---|
| Orta segment mobil performans ve APK boyutu | Hafif, ince ayarlı mobil yol (URP) | Mobil yol var ama daha ağır, paket boyutu büyük |
| UE5'in amiral özellikleri (Nanite, Lumen) | — | Orta segment mobilde zaten kullanılamıyor |
| Benim (Claude) verimliliğim | C#, metin tabanlı sahne/veri; kodun tamamını yazabilirim | C++ + Blueprint (ikili dosya, metinle düzenlenemez) |
| Bu makinede hazırlık | **Kurulu (6000.3.26f1)**; Android build hattı çalışıyor (fart-rafter build'i başarılı) | Kurulu değil, ~100+ GB indirme |
| Mobilde kanıt | Genshin, Honkai Impact 3rd, Zenless Zone Zero Unity tabanlı | PUBG Mobile, Wuthering Waves (Unreal) |
| Lisans | Unity Personal belirli gelir sınırına kadar ücretsiz (güncel sınır kontrol edilecek) | 1 milyon $ brüt üstü %5 royalty |

**Karar önerisi: Unity 6.3 LTS (6000.3.26f1) + URP.**

## 2. Hedef cihaz kademeleri

| Kademe | Örnek cihaz | SoC / GPU | Hedef |
|---|---|---|---|
| **Düşük = taban (test cihazımız)** | **Redmi Note 13 Pro 4G** (senin telefonun), Redmi Note 12 Pro 4G | Helio G99-Ultra / Mali-G57 MC2; Snapdragon 732G / Adreno 618 | **30 FPS kilitli, tam destek**; daha düşük çözünürlük, sade efektler |
| **Orta (referans)** | Redmi Note 12 Pro 5G, **Redmi Note 13 Pro 5G** | Dimensity 1080 / Mali-G68 MC4; Snapdragon 7s Gen 2 / Adreno 710 | **30 FPS kilitli**, 30 dk ısı testini geçmeli |
| **Yüksek** | Snapdragon 8 Gen 2/3, Dimensity 9200+ sınıfı | Adreno 740/750, Immortalis | 60 FPS |
| **Ultra** | Snapdragon 8 Elite, Dimensity 9400 sınıfı | — | 60 FPS, yüksek çözünürlük, ekstra efektler |

**Önemli:** "Redmi Note 12 Pro" adıyla iki farklı telefon var. 5G sürümünde Dimensity 1080, 4G sürümünde Snapdragon 732G kullanılıyor. 4G sürümü Türkiye'de de resmî olarak satıldı ([GSMArena](https://www.gsmarena.com/xiaomi_redmi_note_12_pro_4g_price_availability-news-58100.php), [Xataka](https://www.xatakamovil.com/xiaomi/xiaomi-redmi-note-12-pro-4g-caracteristicas-precio-ficha-tecnica/amp)). Note 12 Pro yalnızca *sınıf örneği*.

**Test cihazımız: Redmi Note 13 Pro** (senin telefonun). Bu adla da iki farklı telefon var:
- **4G sürümü:** Helio G99-Ultra / Mali-G57 MC2. Oyun performansı zayıf; 3DMark Wild Life stres testinde en iyi tur ~1245 ([NextPit](https://nextpit.com/xiaomi-redmi-note-13-pro-4g-review)). → *Düşük* kademe.
- **5G sürümü:** Snapdragon 7s Gen 2 / Adreno 710. AnTuTu'da 4G sürümünden ~%28 hızlı ([NanoReview](https://nanoreview.net/ru/phone-compare/xiaomi-redmi-note-13-pro-4g-vs-xiaomi-redmi-note-13-pro)). Kabaca Note 12 Pro 5G sınıfı. → *Orta* kademe.
- **Sonuç (16.12.2026): Senin telefonun 4G sürümü (Helio G99-Ultra).** Bu yüzden *Düşük* kademe artık "güvenlik ağı" değil, **taban hedef**: oyun senin telefonunda 30 FPS'te akıcı, ısınmadan ve çökmeden çalışmak zorunda. Orada akıcıysa orta kademede kesin akıcıdır.
- **Orta ve yüksek kademeleri nasıl doğrulayacağız?**
  1. Bütçe hesabı ve profil verisi.
  2. Firebase Test Lab'ın ücretsiz kotasıyla gerçek üst segment cihazlarda otomatik oyun testi (Game Loop: video + performans verisi; günlük ücretsiz kota sınırlı, güncelini kontrol edeceğiz).
  3. Fırsat olursa ödünç bir 5G ya da amiral gemisi telefon.
- **Gerçekçi beklenti:** Senin telefonunda görüntü orta kademeden belirgin şekilde sade olacak (daha düşük çözünürlük, daha az gölge ve efekt), ama yine de GoW2'nin (PS2) çok üstünde.

**Güç kıyası (kaba):** Orta segment telefonun GPU'su ham işlem gücünde PS2'nin (GoW2) çok üstünde, PS4'ün belirgin altında; kabaca PS3 / Xbox 360 sınıfı. Ama modern özelliklere (PBR, ASTC, compute shader) ve çok daha fazla RAM'e sahip. Asıl kısıtlar: **dar bellek bant genişliği** ve fansız kasada **ısınma**.
→ *GoW2'den belirgin şekilde iyi grafik orta segmentte gerçekçi bir hedef; PS4 ilk dönem kalitesi yüksek segmentte gerçekçi.*

## 3. Performans bütçeleri

### 3.1 Kare zamanı (düşük ve orta kademe, 30 FPS = 33,3 ms)
- CPU ana iş parçacığı ≤ 14 ms, render iş parçacığı ≤ 10 ms, **GPU ≤ 22 ms**.
- **Kural:** Kare süresini sonuna kadar doldurmak ısınma demektir. Hedef bütçenin ~%70'i; kalan pay ısıl yük için.

### 3.2 Kademe bütçeleri (başlangıç tahmini)

| Kalem | Düşük = taban (Helio G99, senin telefonun) | Orta (Dimensity 1080 / SD 7s Gen 2) | Yüksek (SD 8 Gen 2+) |
|---|---|---|---|
| Hedef FPS | **30 kilitli** | 30 kilitli (isteğe bağlı 60 performans modu) | 60 |
| İç çözünürlük | ~%50–55 (≈1250×560) + FSR1 | ~%60–70 (≈1560×720) + yükseltme | %80–100 + STP |
| Görünür üçgen | ≤ 250–350 bin | ≤ 400–600 bin | ≤ 1,5–2 milyon |
| SetPass / draw call | ≤ 80 / ≤ 250 | ≤ 120 / ≤ 350 | ≤ 250 / ≤ 800 |
| Kahraman modeli | 25–30 bin üçgen (LOD1) | 35–45 bin üçgen, 4 kemik etkisi | 60–80 bin, saç kartları daha yoğun |
| Normal düşman | 6–10 bin üçgen (LOD1) | 10–18 bin üçgen | 20–30 bin |
| Boss | 35–50 bin üçgen | 50–80 bin üçgen (tek) | 100–150 bin |
| Aynı anda aktif düşman | 4–6 | 6–8 | 10–14 |
| Doku belleği | ≤ 400 MB | ≤ 600 MB (ASTC 6×6 / 8×8) | ≤ 1,2 GB |
| Toplam uygulama belleği | ≤ 1,6 GB | **≤ 2 GB** | ≤ 3,5 GB |
| Gölge | Sadece kahraman, 1024, ~15 m; diğerlerine blob gölge | 1 kaskad, 1024–2048, ~25 m; sadece karakterler gerçek zamanlı | 2 kaskad, 2048, ~40 m |
| Partikül | Yarı yoğunluk | Düşük overdraw, mesh tabanlı efekt önceliği | Daha yoğun |
| Parçalama (aynı anda parça / kan izi) | 4 / 8 | 8 / 16 | 16 / 32 |

## 4. Kasma, donma, kapanma ve ısınma önleme

### 4.1 Kasma (stutter)
- **Shader ısıtma:** İlk karşılaşmadaki shader derleme takılmasını önlemek için ShaderVariantCollection ve Unity 6'nın PSO önbellek/ısıtma araçları (6.3'te kesin API'yi doğrulayacağız). Yükleme maskeleri sırasında ısıtılır.
- **Çöp toplayıcı (GC):** Kare başına bellek ayırma yok; havuzlama (düşman, mermi, VFX, ses); artımlı GC.
- **Dövüşte Instantiate yok:** Her şey önceden havuzlanır.

### 4.2 Donma (ANR / uzun kareler)
- Ana iş parçacığında dosya/yükleme yok; Addressables ve asenkron sahne yüklemesi.
- Ağır işler birden fazla kareye bölünür; Burst + Jobs (AI algılama, hedefleme, kalabalık hesapları).

### 4.3 Kapanma (çökme / bellek yetersizliği)
- Sıkı bellek bütçesi; `Application.lowMemory` olayında doku kalitesi düşürme ve kullanılmayanları boşaltma.
- 6 GB RAM'li cihazda test zorunlu.
- Çökme raporlama (Unity Diagnostics ya da Crashlytics).
- Google Play Android vitals eşikleri: kullanıcı tarafından algılanan çökme oranı < %1,09, ANR < %0,47. Bunların üstü mağaza görünürlüğünü düşürür.

### 4.4 Isınma (en kritik konu)
- **Kilitli 30 FPS** (düşük ve orta) + Unity'nin Android kare temposu (Optimized Frame Pacing). 120 Hz ekranı oyunda 60 Hz'e çekmek.
- **Adaptive Performance + Android sağlayıcısı (ADPF):** Cihazın ısı payını okur ve kaliteyi kademeli düşürür (çözünürlük, LOD, gölge mesafesi). Android 12 ve üstünde çalışır ([Android Developers](https://developer.android.com/games/engines/unity/unity-adpf?hl=en), [Unity paketi](https://docs.unity3d.com/Packages/com.unity.adaptiveperformance.google.android@5.1/manual/index.html)).
  - Uyarı: Unity'nin kendi notuna göre bazı cihazlar ısı payını yanlış raporluyor ([changelog](https://docs.unity3d.com/Packages/com.unity.adaptiveperformance.google.android@6.0/changelog/CHANGELOG.html)). → **Yedek plan:** Kare süresi izlemesine dayalı kendi ölçekleyicimiz.
- **Dinamik çözünürlük:** Isı arttıkça iç çözünürlük %70 → %55.
- **GPU yükü:** Overdraw kontrolü (Mali'de en büyük düşman), ASTC, mipmap, LOD, sabit kameralar için pişirilmiş oklüzyon.
- **Isı testi protokolü (her kilometre taşında):** Referans cihazda 30 dk kesintisiz dövüş sahnesi. Ölçülenler: ortalama FPS, %1 en düşük FPS, ısı durumu, pil tüketimi, CPU/GPU frekansları.
  - **Geçme ölçütü (senin telefonunda ve orta kademede):** 30 dk boyunca ortalama ≥ 29,5 FPS, kare düşüşü < %2, ısıl kısıtlama "orta" seviyeyi aşmıyor, pil tüketimi ≤ %25/saat.

## 5. Grafik özellikleri — kademelere göre

| Özellik | Düşük | Orta | Yüksek | Ultra |
|---|---|---|---|---|
| Render yolu | URP Forward+ | ← | ← | ← |
| Grafik API | Vulkan, GLES 3.2 yedek | ← | Vulkan | Vulkan |
| Yükseltme | FSR1 / bilinear | FSR1 ya da STP (cihazda test) | STP | STP |
| Kenar yumuşatma | FXAA | FXAA / STP | STP | STP |
| Işık | Pişirilmiş lightmap + probe | ← | + Adaptive Probe Volumes | ← |
| Gerçek zamanlı gölge | Blob gölge + kahraman | 1 kaskad | 2 kaskad | 4 kaskad |
| SSAO | — | — (pişirilmiş AO) | Düşük | Orta |
| Bloom / LUT / vinyet | Bloom yok | ✔ | ✔ | ✔ |
| Alan derinliği | — | Sadece sinematik | Sinematik + bitirici | ← |
| Hareket bulanıklığı | — | — | Bitiricide | İsteğe bağlı |
| Sis / ışık huzmesi | Yükseklik sisi | + huzme meshleri | + ucuz hacimsel | ← |
| Kumaş / saç fiziği | — | Kemik tabanlı (pelerin) | + saç uçları | ← |
| Kan / parçalama (18+) | ✔ (en çok 4 parça, 8 kan izi) | ✔ (8 / 16) | ✔ (16 / 32) | ✔ (16 / 32) |

- STP, compute shader destekli mobil cihazlarda çalışır ama **OpenGL ES'i desteklemez** ([Unity 6.3 STP](https://docs.unity3d.com/Manual/urp/stp/stp-upscaler.html)). Bu yüzden GLES yedek yolu FSR1/bilinear kullanır.
- **GPU Resident Drawer** (BatchRendererGroup ile otomatik örnekleme) CPU yükünü azaltır. Unity'nin *Fantasy Kingdom* demosunun mobil sürümü bunu kullanıyor ([Unity](https://unity.com/en/demos/fantasy-kingdom)). Faz 0'da Mali üzerinde ölçeceğiz.

## 6. "Sinematik gerçekçi" görünümü mobilde elde etmenin 8 yolu

1. **Işığı pişir.** Gerçekçiliğin büyük kısmı ışıktan gelir: pişirilmiş GI + ışık probları.
2. **Her kamera açısını sahnele.** Yönetmen kamerası sayesinde her açı için ışık kurgusu (anahtar ve kenar ışığı); uzak manzaralar boyalı arka plan, impostor ya da skybox mesh.
3. **Karakter shader'ları:** önceden entegre cilt SSS, anizotropik saç kartları, gerçekçi göz (parallax iris + parlama), gök demiri metal + kor parıltılı runlar.
4. **Renk yönetimi:** Tonemapping + perde başına renk LUT'u (Yer: altın-okra; Tamu: obsidyen-kükürt-kor; Gök: ak-mavi-altın).
5. **Atmosfer:** Yükseklik sisi, ışık huzmesi meshleri, uçuşan toz ve kül partikülleri (ucuz ama etkili).
6. **Animasyon kalitesi poligondan önemlidir:** Kök hareketi, IK ile ayak yerleşimi, ağırlık hissi.
7. **Sinematikler (GoW2 yaklaşımı):** **Açılış sinematiği** ve perde başına 2–3 kilit sahne **önceden işlenmiş video** olacak. Bilgisayarda Unity Recorder ile en yüksek ayarlarda render edilir, telefonda video olarak oynatılır; böylece telefonun gerçek zamanlı çizebileceğinden daha yüksek kalite elde edilir. 1080p H.265 ile 3 dakikalık video yaklaşık 30–60 MB tutar. Video, oyunun ilk karesiyle aynı kadrede biter ve görüntü kesilmeden oynanışa geçilir. Diğer sinematikler gerçek zamanlı (Timeline + Cinemachine, aynı modeller); yüz animasyonu blendshape ile.
8. **VFX:** Mesh tabanlı efekt + flipbook; ekranı kaplayan saydam katman sayısı sınırlı.

## 6A. Vahşet ve parçalama sistemi (PEGI 18, mobil uygun)

- **Yöntem: önceden kesilmiş parçalar.** Oyun sırasında modeli gerçekten kesmek (mesh slicing) mobilde pahalı ve riskli. Bunun yerine her insansı düşman modeli Blender'da (scriptle) belirli yerlerden önceden bölünür: kafa, iki kol, bazı türlerde bacaklar ve gövdenin ikiye ayrılması. Her kesik yüzeyine küçük bir "kesik kapağı" (et/kemik dokulu mesh) eklenir.
- **Çalışma anı:** Öldürücü vuruş gelince ilgili kemiğin ölçeği sıfırlanır (parça gövdeden kaybolur). Havuzdan aynı parçanın fizik nesnesi alınıp vuruş yönünde fırlatılır; kesik noktasında kan fışkırması (partikül), yerde kan izi (mesh decal) çıkar.
- **Bütçe:** Parçalar ~5 sn sonra solar ve havuza döner. Aynı anda en çok 4 / 8 / 16 parça ve 8 / 16 / 32 kan izi (düşük / orta / yüksek); en eski iz silinir. Kan partikülleri düşük overdraw ile.
- **Bellek:** Parçalar ana modelin dokusunu paylaşır (ek doku yok); parça meshleri düşük poligonlu.
- **Boss'lar:** Bitiricilerde el yapımı, sinematik vahşet (özel animasyon + önceden hazırlanmış meshler).
- **Ayar:** "Vahşet: Tam / Azaltılmış". Azaltılmış modda parçalama kapanır, kan azalır; düşük kademede de performans yedeği olarak işe yarar.

## 7. Kod mimarisi

```
Assets/_Kut/
  Scripts/
    Core/          oyun durumu, olay veri yolu, servisler, havuzlama
    Platform/      cihaz kademesi tespiti, Adaptive Performance, kalite ölçekleyici, haptik
    Input/         dokunmatik + gamepad (Input System), hedef yardımı
    Player/        durum makinesi, hareket, geçiş eylemleri (tırmanma, kemend, süzülme)
    Combat/        saldırı verisi (ScriptableObject), hitbox, hasar, hitstop, bitiriciler, QTE
    AI/            düşman durum makineleri, saldırı bileti sistemi, NavMesh
    Camera/        yönetmen kamerası (Cinemachine 3 ray/bölge), dövüş çerçeveleme, boss kameraları
    Puzzle/        etkileşimli nesneler, tetikleyiciler, anahtar-kilit grafiği
    Narrative/     Timeline sinematikleri, video sinematikler, diyalog, altyazı (Türkçe metin tablosu)
    Progression/   Kut ekonomisi, yükseltmeler, kayıt sistemi (sürümlü JSON)
    Audio/         mikser, müzik durumları, dövüş ses katmanları
    UI/            HUD, menüler, dokunmatik düzen editörü
    DebugTools/    performans HUD'u, hile menüsü, otomatik benchmark
  Editor/          build otomasyonu, graybox araçları, saldırı verisi düzenleyici
```

**Paketler:** URP, Cinemachine 3, Timeline, Input System, Addressables, AI Navigation, Animation Rigging, Adaptive Performance + Android sağlayıcı, Burst/Collections/Mathematics.
Oyun yalnızca Türkçe olduğu için Localization paketi şimdilik yok. Bütün metinler yine de tek bir tabloda tutulacak; ileride dil eklemek gerekirse kolay olsun.

## 8. İçerik hattı (teknik kurallar)

- **Model:** FBX, metre ölçeği; LOD0–LOD2 (+ uzak için impostor). Doku seti: Albedo, Normal, MaskMap (metal/AO/detay/pürüzsüzlük paketli).
- **Animasyon:** İnsansı karakterler *Humanoid* (yeniden hedefleme için); canavarlar *Generic*. Saldırılarda kök hareketi.
- **Ses:** Müzik Vorbis (akış), kısa efektler ADPCM.
- **Sahne yapısı:** Her bölüm = alt sahneler zinciri; Addressables ile önden yükleme, arkadan boşaltma.

## 9. Derleme ve dağıtım

- IL2CPP + ARM64, targetSdk 36 (mevcut projeyle aynı), minSdk 29 önerisi (ADPF 12+ cihazlarda devreye girer).
- **Yayın:** Google Play, yalnızca Türkiye, ücretsiz indirme. **Reklam ve satın alma ileride eklenecek, şimdi değil.** Bu yüzden:
  - Şimdi reklam SDK'sı ve ödeme entegrasyonu yok (daha sade kod, daha basit gizlilik beyanı).
  - Kod mimarisinde yeri hazır tutulur: Progression modülünde para birimi ve ürün soyutlaması; ileride reklam/satın alma eklemek mevcut sistemleri bozmaz.
  - Bütün varlıklar ticari kullanıma açık lisanslı seçilir (05_URETIM §2).
  - Not: 18+ oyunlarda reklam ağlarının içerik sınıfı ayarı ona göre yapılır.
- **AAB + Play Asset Delivery.** Play Console yardım sayfasındaki güncel sınırlar: temel modül 200 MB, her asset pack 1,5 GB, modüller + install-time paketlerin toplamı 4 GB, fast-follow/on-demand toplamı 4 GB ([Google Play](https://support.google.com/googleplay/android-developer/answer/9859372)).
  - Plan: temel (kod + menü + Önsöz) → install-time (Perde I) → fast-follow (Perde II ve III).
- **Shader varyant temizliği:** fart-rafter build'i yaklaşık 58 dk sürdü. Varyant sayısını baştan kontrol altında tutacağız.
- **Build otomasyonu:** fart-rafter'daki `BuildAndroid` + `build-sonuc.txt` kalıbını yeniden kullanacağız.

## 10. Ölçüm araçları

Unity Profiler + Profile Analyzer, Frame Debugger, Memory Profiler, Android GPU Inspector, Arm Performance Studio (Mali için Streamline ve Mali Offline Compiler), Perfetto.
**Oyun içi performans HUD'u** (FPS, kare süresi, ısı durumu, bellek) + **otomatik benchmark:** Önsöz arenasında sabit kamera yolu. Yönetmen kamerası sayesinde ölçüm her seferinde aynı ve karşılaştırılabilir.

## 11. Teknik riskler

| Risk | Önlem |
|---|---|
| Mali Vulkan sürücü hataları | GLES 3.2 yedek yolu, cihaz bazlı kara liste |
| ADPF'nin yanlış ısı verisi | Kare süresine dayalı yedek ölçekleyici |
| İlk karşılaşmada shader takılması | Yükleme maskelerinde shader ısıtma |
| 6 GB cihazda bellek | Sıkı bütçe, doku akışı, alt sahne boşaltma |
| Büyük lightmap'ler | Alt sahnelere bölme, düşük kademede yarı çözünürlük |
| Uzun build süreleri | Varyant temizliği, artımlı build, gece build'i |

## 12. Geliştirme bilgisayarı ve build düzeni

Ölçülen (16.12.2026): Intel Core i5-7200U (2 çekirdek / 4 iş parçacığı, 2016 dizüstü işlemcisi), Intel HD Graphics 620 (tümleşik), 16 GB RAM, C: sürücüsünde ~40 GB boş alan. Blender kurulu değil.

### 12.1 Bu bilgisayar neye yeter?

| İş | Durum | Neden |
|---|---|---|
| C# kodlama, belgeler, Git | ✔ Yeterli | Hafif iş |
| Unity'de oynatma (Play Mode), küçük sahne düzenleme | ✔ Yeterli (yavaşça) | Sahneler zaten telefon kalitesinde tasarlanıyor, HD 620 bunları çizebilir; ama 2 çekirdek editörü yavaşlatır |
| İlk proje açılışı, shader derleme | ⚠ Yavaş | 2 çekirdek |
| Tam Android build (IL2CPP) | ✖ Çok yavaş | fart-rafter build'i ~58 dk sürdü |
| Işık pişirme (lightmap) | ✖ Çok yavaş | Tümleşik grafik + 2 çekirdek |
| Sinematik video render | ✖ Çok yavaş | 3 dk ≈ 5.400 kare |
| Yerel AI 3D araçları | ✖ Çalışmaz | NVIDIA ekran kartı yok |

**Sonuç: kısmen yeterli.** Senin önerdiğin düzen en doğrusu: **kodlama ve hafif işler burada; build, ışık pişirme ve sinematik render güçlü bir bilgisayarda**, aradaki köprü GitHub.

**Güçlü bilgisayar için önerilen asgari:** 6+ çekirdekli işlemci (Ryzen 5 / Core i5 10. nesil ve sonrası), NVIDIA GTX 1660 / RTX sınıfı ekran kartı, 16–32 GB RAM, 150 GB+ boş SSD.

### 12.2 Akış

1. **Bu bilgisayarda:** kod + belge + küçük düzenleme → GitHub'daki özel `kut` deposuna push (büyük dosyalar Git LFS ile).
2. **Güçlü bilgisayarda:** pull → gerekiyorsa ışık pişirme ve video render (çıktılar depoya push edilir, burada yeniden üretilmez) → Android build → APK.
3. **Telefona:** APK USB ile ya da GitHub Releases / builds deposu üzerinden yüklenir.

- Unity'nin `Library` klasörü depoya girmez; güçlü bilgisayarda ilk açılış bir kere uzun sürer.
- Güçlü bilgisayarda kurulacaklar: Unity 6000.3.26f1 + Android modülleri, Git + Git LFS.
- **B planı (ikinci bilgisayar yoksa):** GitHub Actions + GameCI ile bulutta build. Ekstra bilgisayar gerekmez, build arka planda çalışır. Ama özel depolarda aylık ücretsiz dakika kotası sınırlı, makineler hızlı değil ve Unity hesap bilgilerinin depo ayarlarına (gizli değişken olarak) senin girmen gerekir.
- **Bu bilgisayarda hızlı deneme:** Development Build + Patch and Run ile yalnızca değişen kod telefona gönderilir (tam build'e göre çok daha kısa; ilk denemede ölçeceğiz).

### 12.3 Disk
Proje bu bilgisayarda da açık olacağı için ~40 GB boş alan yetmez; hedef en az 80–100 GB. Temizlik adayları 16.12.2026'da ölçüldü (oturum notlarında); hiçbir şey kullanıcı onayı olmadan silinmez.

## Araştırma kaynakları

- Redmi Note 13 Pro: [NextPit 4G incelemesi](https://nextpit.com/xiaomi-redmi-note-13-pro-4g-review), [NanoReview 4G–5G karşılaştırması](https://nanoreview.net/ru/phone-compare/xiaomi-redmi-note-13-pro-4g-vs-xiaomi-redmi-note-13-pro), [GSMArena 5G incelemesi](https://www.gsmarena.com/xiaomi_redmi_note_13_pro_5g-review-2660p4.php)
- Redmi Note 12 Pro: [GSMArena incelemesi](https://m.gsmarena.com/xiaomi_redmi_note_12_pro-review-2548p4.php), [Notebookcheck 5G incelemesi](https://www.notebookcheck.net/Xiaomi-Redmi-Note-12-Pro-5G-review-Slim-5G-smartphone-with-OIS-at-flagship-level.709529.0.html), [Gizmochina (Genshin performansı)](https://www.gizmochina.com/?p=493544)
- ADPF / Adaptive Performance: [Android Developers](https://developer.android.com/games/engines/unity/unity-adpf?hl=en), [Unity Android provider 5.1](https://docs.unity3d.com/Packages/com.unity.adaptiveperformance.google.android@5.1/manual/index.html)
- URP: [STP (6.3 LTS)](https://docs.unity3d.com/Manual/urp/stp/stp-upscaler.html), [Fantasy Kingdom demosu](https://unity.com/en/demos/fantasy-kingdom)
- Dağıtım: [Play Asset Delivery sınırları](https://support.google.com/googleplay/android-developer/answer/9859372)
