# KUT — Oynanış Tasarımı (v0.1)

## 1. Tasarım sütunları

1. **Tok vuruş hissi:** Her darbe elde, ekranda ve kulakta hissedilir.
2. **Ölçek ve sinema:** Yönetmen kamerası, devler, set-piece'ler.
3. **Ritim:** Dövüş → geçiş → bulmaca → set-piece → boss döngüsü.
4. **Mobilde adil ve rahat:** Dokunmatikle tam oynanır, gamepad ile parlar.
5. **Kültürel kimlik:** Her mekanik mitolojiden doğar (davul, kemend, körük, balbal, yay…).

## 2. Çekirdek döngü

- **Dakika dakika:** Keşfet → arenaya gir (kapılar mühürlenir) → savaş → Kut topla → bulmaca → ilerle.
- **Bölüm döngüsü:** Yeni silah/büyü/eşya → öğret → test et → diğerleriyle birleştir → boss.
- **Meta döngü:** Kut ile silah ve büyü seviyesi; Töz / Kam Tüyü / Börü Dişi ile can, büyü ve öfke barları.

## 3. Kontroller

### 3.1 Dokunmatik (varsayılan düzen)

```
┌──────────────────────────────────────────────────────────────┐
│ [Can▬▬▬][Büyü▬▬][Öfke▬]                        Kut: 1250  ⏸   │
│                                                              │
│                                              (Büyü)  (Öfke)  │
│                                          (Blok)              │
│   ( joystick )                       (YAKALA)   (AĞIR)       │
│   sol yarının herhangi bir yeri       (HAFİF)   (ZIPLA)      │
│                                     [Silah⇄] [Yay]  ↔ kaydır=kaçış │
└──────────────────────────────────────────────────────────────┘
```

- **Kamera kontrolü yok** (yönetmen kamerası), bu yüzden sağ başparmak tamamen dövüşe ayrılır. GoW2'nin kamera tercihi mobilde en büyük avantajımız.
- **Kaçış:** Sağ yarıda herhangi bir yöne hızlı kaydırma (ya da isteğe bağlı kaçış düğmesi).
- **Büyü:** Dokununca son büyü; basılı tutunca 4'lü radyal menü.
- **Yay:** Basılı tut → otomatik hedef + nişan çizgisi, bırak → atış.
- **Erişilebilirlik:** Kombo yardımı (Hafif'i basılı tutunca otomatik kombo), QTE'yi otomatik yapma ya da "basılı tut" seçeneği, düğme düzeni/boyut/opaklık ayarı, sol el modu, titreşim şiddeti.

### 3.2 Gamepad
Xbox, PlayStation ve genel Bluetooth gamepad'ler (Unity Input System). GoW tarzı eşleme: □ hafif, △ ağır, ○ yakala, ✕ zıpla, L1 blok, R analog kaçış, L2 büyü, R2 yay.

### 3.3 Hedef yardımı
Yumuşak hedefleme: saldırı yönü joystick yönündeki en uygun düşmana kayar (açı + mesafe + tehdit puanı). Dokunmatikte yardım daha güçlü, gamepad'de daha hafif.

## 4. Dövüş sistemi

### 4.1 Temel hareketler

| Hareket | Girdi | Amaç |
|---|---|---|
| Hafif kombo | H-H-H(-H) | Hızlı, geniş yay, kalabalık kontrolü |
| Ağır kombo | H-H-A, A-A | Güçlü, sendeletir, fırlatır |
| Şarjlı ağır | A basılı tut | Zırh kırma, alan hasarı |
| Fırlatma + hava kombosu | A (yukarı) → Zıpla → H… | Havada kombo, yere çakma |
| Kemend çekme | Yakala (uzaktaki hedefe) | Düşmanı kendine çek / kendini düşmana fırlat |
| Yakalama | Y (yakındaki hedefe) | Fırlat, parçala, kalkan olarak kullan |
| Blok / Parry | B basılı / doğru anda B | Savunma; parry = karşı saldırı penceresi + kısa ağır çekim |
| Kaçış | Kaydır | Yaklaşık 0,25 sn dokunulmazlık |
| Büyü | Büyü | Alan kontrolü, bulmaca |
| Öfke | Öfke (bar doluyken) | Geçici güç modu |

### 4.2 Vuruş hissi reçetesi

- **Hitstop (kare dondurma):** hafif 40–60 ms, ağır 80–120 ms, bitirici 150 ms ve üstü + ağır çekim.
- **Kamera:** Cinemachine Impulse sarsıntısı, ağır vuruşta kısa FOV pompası.
- **Düşman tepkileri:** sendeleme, geri itilme, havaya kalkma, yere düşme, parçalanma.
- **VFX:** kıvılcım, kan ve parçalama (bkz. §4.11), silah izi (trail).
- **Ses katmanları:** savrulma + darbe + et/metal + düşman sesi.
- **Haptik:** Hafif/ağır/bitirici için farklı Android titreşim desenleri.

### 4.3 Saldırı verisi (veri odaklı tasarım)
Her saldırı bir veri dosyası (ScriptableObject) olacak: animasyon, başlangıç/aktif/toparlanma kareleri, iptal pencereleri, hitbox şekli, hasar, sendeleme gücü, hitstop, VFX/SFX ve kamera etkisi.
→ Sen Unity içinde **kod yazmadan** dengeleme yapabileceksin; ben de sistemleri bu verinin üzerine kuracağım.

### 4.4 Savunma kuralları
- **Parry penceresi** yaklaşık 150 ms (zorluk seviyesine göre değişir).
- **Renk kodları:** Beyaz parlama = engellenebilir. **Kırmızı parlama = engellenemez** (sadece kaçış). Mavi = parry'ye özellikle açık.

### 4.5 Yakalama ve bitiriciler
- Küçük düşmanlar her an yakalanır.
- Büyük düşmanlar: canı azalınca başında **Y** ikonu çıkar → sinematik bitirici.
- **QTE:** 2–4 adım, büyük ikonlar, dokunma/kaydırma. **Hata hasar verir ama öldürmez** (GoW2'nin zayıf yanını düzeltiyoruz).
- Bitirici ödülü: fazladan Kut, yeşil can küresi ya da mavi büyü küresi (düşman türüne göre).
- **Örnek bitiriciler (GoW2 sertliğinde):** Körmös'ün kafasını kemendle koparmak; Kalkanlı Körmös'ü kendi kalkanıyla ikiye bölmek; Karakoncolos'un çenesini ayırmak; Kerey Han'ı atından çekip boynunu kesmek; Tepegöz'ün başını kendi kılıcıyla kesmek (Dede Korkut'ta Basat'ın yaptığı gibi); Evren'in gözünden beynine kılıç saplamak.

### 4.6 Silahlar

**Karar (16.12.2026):** Oyun **yalnızca Ay Kılıçları ile başlar.** Diğer bütün silahlar boss keserek, bölüm geçerek ya da keşifle kazanılır. Her silahın kendi güçlendirme yolu vardır.

| Silah | Nasıl kazanılır? | Bölüm | His | Özel yetenek | Hangi soruya cevap? |
|---|---|---|---|---|---|
| **Ay Kılıçları**: kemende bağlı çift hilal kılıç, gök demirinden | Başlangıç silahı | Önsöz | Orta hız, geniş yay | Kemend çekme, sallanma, uzaktan yakalama | Kalabalık, orta menzil |
| **Ata Yayı** | **Keşif:** babanın kurganı, balbal bulmacası | 1 | Nişan, uzaktan | Ok türleri büyülerle birleşir (Od oku = ateş, Yel oku = itme) | Uzak hedef, bulmaca anahtarı (ip kesme, hedef vurma) |
| **Tepegöz Gürzü** | **Boss:** Kör Tepegöz | 2 | Yavaş, çok güçlü | Zırh/kalkan kırma, yer sarsma | Kalkanlı ve zırhlı düşmanlar, kırılabilir duvarlar |
| **Börü Pençeleri** *(gizli)* | **Keşif:** Demir Dağ'daki gizli Kök Börü tapınağı (isteğe bağlı) | 3 | Çok hızlı pençe kombinasyonları | Kanatma hasarı, tek hedefe yüksek hasar | Tek güçlü düşman, düellolar |
| **Kara Kamçı** *(gizli)* | **Keşif + mini boss:** Kıl Köprü altındaki gizli mağara | 5 | Uzun menzil, akıcı | Düşmanları birbirine bağlama, kalkan çekip alma | Dağınık kalabalık |
| **Kızagan Süngüsü** | **Bölüm sonu:** Kızagan'ın sınavı | 7 | Hızlı dürtme, menzilli | Patlayan uç fırlatma, havadaki düşmanı düşürme | Uçan ve uzak düşmanlar |
| **Tengri Kılıcı** (final) | **Hikâye:** Ülgen'in örsünde dövülür | 9 | Devasa, ışık saçan | Kut tüketen yıkıcı saldırılar | Final savaşları |

Perde I (ilk yayın) içinde 4 silah var: Ay Kılıçları, Ata Yayı, Tepegöz Gürzü ve gizli Börü Pençeleri.

#### Silah güçlendirme
- **5 seviye.** Seviye 1→4 **Kut** ile alınır. Seviye 5 (**Uyanış**) için Kut'un yanında **Gök Demir** gerekir: gizli yerlerde, boss'lardan ve zor sınavlardan çıkan nadir maden. Keşfe ödül vermenin ana yolu bu.
- **Her seviyede:** hasar artışı + yeni hareket/kombo.
  - Seviye 3: silahın büyüyle birleşen özel hareketi açılır (ör. Ay Kılıçları + Od = alevli kemend savuruşu).
  - Seviye 5: görsel değişim (silahın runları yanar, izi değişir).
- **Nerede:** Ocak noktalarında. Kayıt yeri aynı zamanda demirci ocağıdır ve Bars silahını kendi döver (kısa, atlanabilir dövme animasyonu). Ocaklar sık olduğu için mobilde rahat.
Benzerlik notu: GoW2'deki zincirli bıçakların *rolünü* (geniş alan + çekme) alıyoruz; görünüm ve hareket seti farklı (hilal kılıç + kemend, Türk kılıç tekniği esintili).

### 4.7 Büyüler (4)

| Büyü | Dövüşte | Bulmacada |
|---|---|---|
| **Yel Ana'nın Nefesi** | İleri doğru kasırga: iter, havaya kaldırır, Çor bulutlarını dağıtır | Değirmen/yelken çevirme, toz/sis temizleme |
| **Od Ana'nın Közü** | Çevreye ateş halkası; zırhı ısıtıp yumuşatır | Ocak yakma, buz eritme, körükler |
| **Ayaz'ın Nefesi** | Dondurma; donan düşman tek vuruşla kırılır | Suyu/şelaleyi dondurup platform yapma |
| **Yer Ana'nın Öfkesi** | Deprem: alan sersemletme | Çatlak duvar ve sütun yıkma |

Büyüler mavi barı tüketir. Her büyünün 3 seviyesi var.

### 4.8 Öfke: Kök Börü
Bar dolunca Bars'ın etrafında hayalet kurtlar belirir; saldırılar kurt pençesi izleri bırakır, hasar artar, sendelemez. Süre 10–15 sn; düşman öldürdükçe uzar. Bölüm 9'da **Ak Öfke**'ye yükselir.

### 4.9 Düşman listesi (her düşman bir soru)

| Düşman | Perde | Davranış | Oyuncuya sorduğu soru |
|---|---|---|---|
| Körmös (kılıç/mızrak) | I–II | Erlik'in dirilttiği ölü asker (et ve kemik, parçalanabilir) | Kombo öğren |
| Kalkanlı Körmös | I–II | Önden blok | Ağır saldırı / gürz / arkaya geç |
| Körmös Okçu | I–II | Uzaktan atış | Kemendle çek |
| Kara Atlı | I | Hızlı geçişli saldırı | Yay ile düşür, zamanla |
| Abası | II | Tek bacakla sıçrayarak saldırır | Havada yakala, hava kombosu |
| Çor | II | Uçan zehir bulutu | Yel Ana ile dağıt |
| Al Karısı | II | Görünmez | Kam Davulu ile görünür kıl |
| Demir Döküm | I–II | Zırhlı, yavaş | Od ile ısıt, gürzle kır |
| Karakoncolos | I–II | Dev, tutar ve fırlatır | Kaç, sonra yakala-bitir |
| Yalmavuz (mini boss) | II | Çok başlı dev | Başları tek tek kes |
| Kara Kuş | III | Havadan dalış | Yay/süngü ile düşür |
| Kara Oğlan askerleri | III | Karışık birlikler | Bütün araçları birleştir |

**Kalabalık kuralı:** Aynı anda en fazla 2–3 düşman saldırır (**saldırı bileti sistemi**). Diğerleri çember çizer, tehdit eder, pozisyon alır. Hem adil hem de mobilde işlemci dostu.

### 4.10 Boss'lar

| Boss | Bölüm | Ölçek | Fazlar ve ana mekanik |
|---|---|---|---|
| Evren | Önsöz | Dev | 1) Surlara çarpan baş → zayıf nokta 2) Kuleye tırmanış + kaçış 3) Gözüne bitirici |
| Kerey Han | 1 | Atlı | At üstü kovalamaca → yaya düello |
| Kör Tepegöz | 2 | Dev | Sesle avlanır; çan/taş ile yönlendir, sırtına tırman |
| Temir Han | 3 | Büyük | Körüklerle ısıt → gürzle zırhı kır → çekirdeğe saldır |
| Karaş | 4 | İnsan boyu | Zifiri karanlık; davul vuruşlarıyla görünür |
| Albastı | 5 | İnsan boyu | Rüya dünyası değişir; illüzyon kopyaları |
| Matır | 6 | İnsan boyu | Saf düello: Bars'ın hareket setinin karanlık aynası |
| Uçar Han | 7 | Hava | Düşerken dövüş + süzülme |
| Kızagan'ın Avatarı | 7 | İnsan boyu | Sınav: parry ustalığı |
| Yutpa (iç) | 8 | Kozmik | Bedenin içinde organ mekanizmaları |
| Erlik'in Gölgesi | 9 | Dev | Gök savaşı ortasında, Ak Oğlanlarla birlikte |
| Tolun | 10 | 3 faz | Düello → dev ışık formu → "El Uzat" finali |

### 4.11 Vahşet (PEGI 18)

**Karar (16.12.2026):** Oyun **18+** olacak. GoW2'deki gibi kafa kesme, uzuv koparma ve vahşi bitiriciler hem normal dövüşte hem bitiricilerde var.

- **Silaha göre ölüm:**

| Silah | Öldürücü vuruşta |
|---|---|
| Ay Kılıçları | Kafa ya da kol koparma; ağır vuruşta gövdeyi ikiye bölme |
| Tepegöz Gürzü | Ezme: kafa ve gövde parçalanır, düşman duvara yapışır |
| Kızagan Süngüsü | Saplayıp havaya kaldırma, fırlatma |
| Börü Pençeleri | Parçalama, göğüs açma |
| Kara Kamçı | Uzuv koparıp çekme |
| Ata Yayı | Saplanan ok; şarjlı atışta kafa koparma |

- **Kimler parçalanır:** Et ve kemikten olanlar (Körmös, Kara Atlı, Abası, Karakoncolos, devler, Kara Oğlan askerleri). Ruh düşmanlar (Çor, Al Karısı) kara duman ve kıvılcımla dağılır.
- **Sınır:** Vahşet yalnızca savaştaki düşmanlara. Savunmasız insanlara, çocuklara ve hayvanlara vahşet yok (hem hikâyenin ruhuna hem mağaza kurallarına uygun).
- **Ayar:** "Vahşet: Tam / Azaltılmış" (azaltılmışta parçalama kapanır, kan azalır). Yaş etiketi oyundaki en yüksek içerikten belirlendiği için bu ayar 18+'yı değiştirmez.
- **Teknik yöntem:** 04_TEKNIK §6A.

## 5. Bulmacalar

**İlkeler:** Kısa (1–5 dk), görünür, mantıklı. Her eşya kendi bulmaca türünü öğretir. **İpucu sistemi:** 2 dakika takılınca Umay'ın ak kuğusu ipucu yönüne süzülür (kapatılabilir). Çözümün ardından mutlaka bir ödül gelir.

| Bulmaca türü | Bölüm | Açıklama |
|---|---|---|
| Balbal yönü | 1 | Kurgan başındaki taş heykelleri doğuya çevir (gerçek gelenek) |
| Göktürk yazısı | Her yer | Kapı mühürleri Orhun yazıtlarından kelimelerle açılır (Tengri, Türk, kut…). Oyuncu farkında olmadan alfabeyi öğrenir |
| Koç postu gizliliği | 2 | Sürünün arasında Tepegöz'ün elinden geçiş |
| Yetmiş körük | 3 | Su çarkı + rüzgâr + ateş zinciri; bölüm boyu süren büyük bulmaca |
| Kemend | Her yer | Çekme, sallanma, ağırlık ve karşı ağırlık |
| Kam Davulu | 4+ | Gerçek dünya ↔ ruh katmanı (yalnızca birinde var olan köprü, kapı, ruhlar) |
| Ayaz | 5+ | Suyu ve şelaleyi dondurup platform yapmak |
| Ay Aynası | 8 | Işık yönlendirme, gizli yazıyı görünür kılma |
| Dev mekanizmalar | 8 | Yutpa'nın içindeki organ kapakları |
| Zamanlı kapılar | Her yer | Affedici süreler, net görsel sayaç |

## 6. Keşif ve geçiş

- **Yapı:** Yarı doğrusal bölümler + yan cepler + 3 merkez alan (Ötüken, Erlik'in Sarayı avlusu, Altın Dağ).
- **Geçiş eylemleri:** Tırmanma duvarı, kemend sallanma, denge kirişi, kenara tutunma, yüzme/dalma (Su Mührü), süzülme (Hüma Kanadı), at sürme (Bozkır), Tulpar uçuşu.
- **Yükleme maskeleri:** Dar geçit, tırmanma, ağır kapı itme, iniş/çıkış. Oyuncu yükleme ekranı görmez.
- **Kayıt:** **Ocak** (kutsal ateş) noktaları + sık otomatik checkpoint. Boss'larda faz checkpoint'i.

### Toplanabilirler

| Öğe | İşlev |
|---|---|
| Kut küreleri (altın) | Para ve deneyim: silah/büyü yükseltme |
| Yeşil küre / mavi küre | Can / büyü doldurma |
| **Töz** (6 → 1 can artışı) | Can barı uzar |
| **Kam Tüyü** (6 → 1 büyü artışı) | Büyü barı uzar |
| **Börü Dişi** (6 → 1 öfke artışı) | Öfke barı uzar |
| **Bengü Taşlar** | Yazıtlı bilgi taşları; okununca Ozan anlatır (dünya bilgisi) |
| Adak Çanakları | Renkli sandıklar: yeşil (can), mavi (büyü), altın (Kut) |
| Gizli Hazineler | Konsept sanat, kostüm, müzik (Yeni Oyun+) |

## 7. İlerleme ve tekrar oynanabilirlik

- **Yükseltme:** Ocak noktalarında (demirci ocağı). Silahlar 1–5 (5. seviye Gök Demir ister), büyüler 1–3, öfke 1–3.
- **Zorluk:** Er (kolay) · Alp (normal) · Kağan (zor) · **Tengri** (oyunu bitirince açılır).
- **Yeni Oyun+:** Kostümler (Ötüken Bekçisi, Kara Atlı, Kam Bars…) ve hazine efektleri.
- **Kızagan'ın Sınavları:** Arena görevleri (GoW2'deki Titanların Sınavı benzeri).

## 8. Örnek ritim grafiği: Önsöz (~28 dk)

| Dakika | Olay | Tür |
|---|---|---|
| 0:00 | **Açılış sinematiği:** Ozan, üç dünya, Ötüken şöleni, tutulma, saldırı (bkz. 02_HIKAYE, Önsöz) | Önceden işlenmiş video (2–3 dk) |
| 3:00 | Bars surlardan atlar; görüntü kesilmeden oyuncu kontrolüne geçer | Geçiş anı |
| 3:30 | Surlarda öğretici dövüş (hafif/ağır) | Dövüş |
| 5:30 | Kemendle duvar tırmanışı ve sallanma | Geçiş |
| 7:30 | Kalkanlı Körmös → yakalama/bitirici öğretimi | Dövüş |
| 9:30 | Evren'in ilk görünüşü, kuleye sarılma | Sinematik / set-piece |
| 10:30 | Evren faz 1: baş surlara çarpar | Boss |
| 13:30 | Kale içinde kısa bulmaca (çark + kemend) | Bulmaca |
| 15:30 | Arena: 8–10 Körmös dalgası | Dövüş |
| 18:30 | Evren faz 2: kuleye tırmanış, kaçış | Boss / geçiş |
| 21:30 | Evren faz 3: gözüne bitirici | Boss / sinematik |
| 23:30 | Tolun'un ihaneti | Sinematik |
| 25:30 | Uyuyan halk, Ay Ece, Umay | Duygusal sinematik |
| 28:00 | Bölüm sonu | — |

## 9. Mobil oturum tasarımı

- 10–20 dakikalık bölümcükler; her biri kendi içinde tamamlanır.
- Telefon çağrısı ya da arka plana alma → anında duraklatma; dönünce kaldığı yerden devam.
- Boss ölümlerinde faz checkpoint'i; tekrar denemek 5 saniyeyi geçmez.
- Isınma uyarısı yerine sessiz uyarlanabilir kalite (oyuncu fark etmez).

## 10. Arayüz (HUD ve menüler)

- **Minimal HUD:** Sol üstte can/büyü/öfke barları (kut motifli), sağ üstte Kut sayacı. Dövüş dışında düğmeler soluklaşır, sinematiklerde HUD gizlenir.
- **Görsel dil:** Göktürk yazısı süslemeler, keçe ve deri dokuları, bronz ve gök demiri çerçeveler. Abartısız ve okunaklı.
- **Dil:** Yalnızca Türkçe (arayüz, altyazı, seslendirme).
- **Altyazı:** Büyük, kontrastlı, konuşmacı rengi kodlu.
