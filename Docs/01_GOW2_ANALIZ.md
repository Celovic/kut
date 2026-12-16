# God of War II — Referans Analizi

> Amaç: GoW2'yi "neden bu kadar iyi hissettiriyor?" sorusuyla incelemek; neyi **alacağımızı**, neyi **mobile uyarlayacağımızı**, neyi **kaçınacağımızı** belirlemek.
> Not: Hiçbir GoW karakteri, ismi, görseli, sesi veya silah tasarımı birebir kullanılmayacak. Aldığımız şey *tasarım dersleri*.

## 1. Künye

- **God of War II** — Santa Monica Studio, PS2, Mart 2007. Yönetmen: Cory Barlog.
- Tür: Üçüncü şahıs, sabit/yönetmen kameralı hack-and-slash aksiyon-macera.
- Süre: ilk oynanışta yaklaşık 10 saat.

## 2. Neden çalışıyor? (8 tasarım sütunu)

| # | Sütun | GoW2'de nasıl? | KUT için ders |
|---|-------|----------------|---------------|
| 1 | **Güç fantezisi + ölçek** | Küçük insan, dev düşmanlar; açılışta Rodos Kolosu | Oyuna *en büyük* sahnelerden biriyle başla (bizde: Evren ejderinin kaleye sarılması) |
| 2 | **Ritim döngüsü** | Dövüş → geçiş/tırmanma → bulmaca → set-piece → boss; her 10–15 dk'da "vay be" anı | Her bölümün ritim grafiğini önceden çiziyoruz (bkz. 03_OYNANIS §8) |
| 3 | **Erişilebilir ama derin dövüş** | Birkaç tuşla gösterişli komboya ulaşılır; ustalık parry, kaçış, büyü yönetiminde | Az tuş, çok ifade; dokunmatikte de aynı ilke |
| 4 | **Yönetmen kamerası** | Oyuncu kamerayı çevirmez; her açı sahnelenmiş | Hem sinematik hem **mobilde büyük avantaj**: performans + sağ başparmak boşta kalır (aşağıda) |
| 5 | **Kesintisiz dünya** | Yükleme ekranı neredeyse yok; akış tırmanma/kapı/asansörle maskelenir | Addressables + alt sahne akışıyla aynısını yaparız |
| 6 | **Ödül döngüsü** | Kırmızı küreler, renkli sandıklar, Gorgon Gözü (+can), Anka Tüyü (+büyü) | Kut küreleri, Töz / Kam Tüyü / Börü Dişi |
| 7 | **Sunum** | Orkestra, anlatıcı (Gaia), sinematik bitiriciler | Ozan anlatıcı + kopuz/kam davulu + orkestra |
| 8 | **Tekrar oynanabilirlik** | Titan zorluğu, Titanların Sınavı, kostümler, Yeni Oyun+ kupları | Tengri zorluğu, Kızagan'ın Sınavları, kostümler |

## 3. Sistem sistem inceleme

### 3.1 Dövüş
- **Ana silah:** Zincirli çift bıçak — geniş yaylarla kalabalık kontrolü, hem yakın hem orta menzil.
- **Hafif / ağır saldırı** kombinasyonları; silah seviyesi arttıkça yeni hareket açılır.
- **Yakalama (grab):** Küçük düşman her an tutulur; büyük düşmanda canı azalınca başında ikon çıkar → **sinematik bitirici (QTE)**.
- **Savunma:** Blok, zamanlı blok (Altın Post ile karşılık/yansıtma), sağ analogla kaçış yuvarlanması.
- **Hava dövüşü:** Fırlat, havada kombo, yere çak.
- **Büyüler (4):** Typhon's Bane, Cronos' Rage, Head of Euryale, Atlas Quake — her biri hem dövüş hem bazen bulmaca aracı.
- **Öfke modu (Rage of the Titans):** Bar dolunca geçici güç.
- **Yan silahlar:** Barbarian Hammer, Spear of Destiny; finalde Blade of Olympus.
- **Düşman tasarım ilkesi:** Her yeni düşman oyuncuya yeni bir **soru** sorar (kalkanlı → kır; uçan → yakala/düşür; dev → zayıflat-bitir). Bu ilkeyi aynen alıyoruz.
- **Arenalar:** Kapılar mühürlenir, dalgalar halinde düşman gelir; temizleyince yol açılır.

### 3.2 Bulmacalar
- Fiziksel ve çevresel: blok itme, kaldıraç, heykel yerleştirme, su seviyesi, çarklar, zamanlı kapılar.
- **Eşya bulmacası:** Kader Muskası (zamanı yavaşlatma), İkarus Kanatları (süzülme), Altın Post vb.
- Çoğu kısa (1–5 dk), görünür ve mantıklı. **Kalıp:** yeni eşya → öğret → test et → diğerleriyle birleştir.

### 3.3 Keşif ve geçiş
- Tırmanma duvarları, ip/çubuk, sallanma noktaları, denge kirişleri, süzülme, **Pegasus uçuş bölümleri**.
- Yarı doğrusal yapı; yan dallarda sandık ve toplanabilir; hafif geri dönüş (yeni eşya ile açılan yollar).

### 3.4 Boss tasarımı
Açılış devi (Rodos Kolosu), atlı/uçan düşman, insan boyu düellolar (Theseus, Perseus), canavarlar (Euryale), finalde baş tanrı.
**Ders:** Ölçek çeşitliliği (dev → insan boyu düello → hava/yükseklik), çok fazlı yapı, her fazda ortam değişimi.

### 3.5 Teknik zekâ (PS2'de nasıl başardılar?)
- Sabit kamera sayesinde **sadece görünen yeri** çizmek; uzak manzaralar boyalı arka plan/skybox.
- Sürekli veri akışı (streaming) ile yükleme gizleme.
- Az sayıda ama çok iyi animasyonlu karakter; ışık ve atmosferle "büyük" görünen sahneler.

> Bu hilelerin neredeyse hepsi **bugünün orta segment telefonunda** da birebir işe yarar. GoW2'nin yaklaşımı mobile çok uygun.

## 4. Zayıf yönler (kaçınacaklarımız)

| GoW2'deki sorun | KUT'taki çözüm |
|-----------------|----------------|
| QTE yoğunluğu, ezber, hata = ölüm | QTE az ve affedici; hata hasar verir ama öldürmez; erişilebilirlik ayarıyla otomatik/basılı tut |
| Sabit kamerada derinlik algısı → anlamsız platform ölümleri | Kenarlarda yumuşak tutunma, düşüşte yakın checkpoint, net gölge/derinlik ipuçları |
| Bazı zamanlı bulmacalarda deneme-yanılma (ör. Zaman Atları bulmacası) | Görsel geri bildirim, ipucu sistemi (2 dk takılınca Umay'ın kuğusu) |
| Uçuş bölümleri yüzeysel | Atlı okçuluk kovalamacası (Bozkır) + Tulpar uçuşu kısa ve yoğun |
| Geri dönüş bazen yorucu | Kısa yollar, açılan kısayollar |
| Kalabalıkta düşman okunabilirliği | Saldırı uyarıları renk kodlu (kırmızı = engellenemez), efekt yoğunluğu sınırı |

## 5. Mobil çeviri tablosu

| GoW2 öğesi | Mobilde karşılığı |
|------------|-------------------|
| Sabit/yönetmen kamera | **Avantaj:** kamera kontrolü yok → sağ başparmak tamamen dövüşe; kamera açısı bilinen sahneler agresif optimize edilir |
| 6–8 tuşlu gamepad şeması | Dokunmatikte 4 büyük + 4 küçük düğme, kaydırma ile kaçış; gamepad desteği tam |
| QTE bitiriciler | Büyük ikon + dokunma/kaydırma; isteğe bağlı otomatik |
| Uzun kesintisiz bölümler | 10–20 dk'lık bölümcükler, sık otomatik kayıt, arka plana alınca anında duraklat |
| CG ara sahneler | Gerçek zamanlı Timeline sinematikleri (boyut tasarrufu, aynı modeller) |
| Gamepad titreşimi | Android haptik desenleri |
| 60 FPS hedefi | Orta segmentte 30 FPS kilitli (+ isteğe bağlı performans modu), yüksek segmentte 60 FPS |

## 6. Pazar ve rakip kısa bakış

- **Mobilde Unity ile üst kalite aksiyon mümkün:** Genshin Impact, Honkai Impact 3rd, Zenless Zone Zero gibi oyunlar Unity tabanlı. Ancak bunlar gacha/F2P ve dev ekiplerin işi.
- **Ders (performans):** Genshin Impact, Redmi Note 12 Pro'da ortalama 40 FPS'in altında ve dalgalı çalışıyor; inceleme 30 FPS kilidi öneriyor ([Gizmochina](https://www.gizmochina.com/?p=493544)). → *Sabit ve kilitli kare hızı*, yüksek ama dalgalı FPS'ten iyidir.
- **Benzer niş:** *Blade of God X: Orisols* (İskandinav mitolojili karanlık aksiyon RPG). Kullanıcı yorumları orta segment performansında karışık; bazıları akıcı, bazıları takılma/çökme bildiriyor ([gamebrain](https://gamebrain.co/game/blade-of-god-x-orisols-1)). → İlk izlenimi performans belirler.
- **Boşluk:** Türk mitolojisi temelli, premium hissiyatlı, sinematik bir hack-and-slash mobilde yok denecek kadar az. Yerli kitlede mitoloji/tarih ilgisi yüksek; global kitle için "keşfedilmemiş mitoloji" çekici.

## 7. Özet: alıyoruz / uyarlıyoruz / almıyoruz

| Alıyoruz | Uyarlıyoruz | Almıyoruz |
|----------|-------------|-----------|
| Yönetmen kamerası, ritim döngüsü, ölçek | Kontroller (dokunmatik), QTE (affedici), oturum süresi | Yunan mitolojisi öğeleri, Kratos benzeri görünüm/kişilik |
| Düşman = yeni soru ilkesi | Uçuş bölümleri → atlı kovalamaca + kısa Tulpar uçuşu | Zincirli bıçakların birebir görünüş/hareketi |
| Silah/büyü/eşya yapısı (benzer ama özgün) | Grafik: PS2'nin çok üstü, ama ısınmaya göre ölçekli | İntikam + kader + baş tanrıyı devirme hikâye omurgası |
| Kesintisiz dünya, renkli sandıklar, sayaçlı artırıcılar | Yükleme maskeleri (Addressables) | Cezalandırıcı deneme-yanılma bulmacaları |
