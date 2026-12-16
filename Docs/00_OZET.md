# KUT — Proje Özeti (Ön Üretim v0.3)

*16.12.2026 · Durum: araştırma ve planlama · v0.3: kullanıcı kararlarının ikinci turu işlendi*

## Tek cümlede oyun
Türk mitolojisinin üç dünyasında (Yer, Tamu, Gök) geçen; God of War 2 tarzı sinematik ve vahşi dövüş, bulmaca ve keşif sunan; Android telefonlar için optimize edilmiş, tek oyunculu, ücretsiz indirilen 18+ aksiyon-macera.

## Kimlik

| | |
|---|---|
| Kod adı | **KUT** (Gök'ten verilen can gücü, talih, yönetme hakkı) |
| Kahraman | **Bars Alp**: demirci-savaşçı |
| Karşıt güç | **Tolun** (Bars'ın kan kardeşi, kam) + **Erlik Han** |
| Tema | *"Kut verilir, alınmaz."* GoW2'deki intikamın tersine: fedakârlık |
| Tür | Üçüncü şahıs, yönetmen kameralı aksiyon-macera |
| Yaş sınırı | **18+** (kafa kesme, uzuv koparma, vahşi bitiriciler; GoW2 gibi) |
| Motor | Unity 6.3 LTS (6000.3.26f1, kurulu) + URP |
| Platform | Yalnızca Android (oyun tutarsa iOS) |
| Pazar ve dil | Yalnızca Türkiye, yalnızca Türkçe |
| İş modeli | Şimdi ücretsiz indirme; reklam ve satın alma ileride |
| Ekip ve bütçe | Sen + ben; sıfır bütçe (tek zorunlu masraf: 25 $ Google Play hesabı) |
| Cihaz kademeleri | **Düşük = taban: senin telefonun** (Redmi Note 13 Pro 4G, Helio G99) · Orta: Note 12 Pro 5G / Note 13 Pro 5G sınıfı · Yüksek: Snapdragon 8 Gen 2+ |
| Çalışma düzeni | Kodlama bu bilgisayarda; build, ışık pişirme ve sinematik render güçlü bir bilgisayarda (GitHub üzerinden) |

## Alınan kararlar

**16.12.2026, birinci tur**
1. **Tek başlangıç silahı:** Ay Kılıçları (kemende bağlı çift hilal). Diğer silahlar boss keserek, bölüm geçerek ya da keşifle kazanılır (2 tanesi tamamen gizli). Her silah 5 seviye; 5. seviye keşifle bulunan **Gök Demir** ister (03_OYNANIS §4.6).
2. **Oyun sinematik bir hikâye anlatımıyla başlar** (GoW2 gibi): 2–3 dk'lık önceden işlenmiş açılış videosu, sonunda görüntü kesilmeden oynanışa geçiş (02_HIKAYE Önsöz, 04_TEKNIK §6).
3. **Sen + ben, sıfır bütçe:** Yalnızca ücretsiz ve ticari kullanıma açık varlıklar; Blender işlerini scriptlerle otomatikleştirme; karanlık ve atmosferik sanat yönetimi (05_URETIM).
4. **Yalnızca Android**, iOS sonra.
5. **Yalnızca Türkçe**, yalnızca Türkiye. Anlatının yükünü Ozan anlatıcı taşır, böylece seslendirme ihtiyacı azalır.
6. **İsimler onaylandı:** KUT, Bars, Tolun.

**16.12.2026, ikinci tur**
7. **Ücretsiz indirme;** reklam ve satın alma ileride eklenecek. Şimdi SDK yok ama kodda yeri hazır tutuluyor; bütün varlıklar ticari kullanıma açık lisanslı (04_TEKNIK §9).
8. **18+ vahşet:** Kafa kesme, uzuv koparma, silaha göre ölüm, vahşi bitiriciler. "Vahşet: Tam / Azaltılmış" ayarı var (03_OYNANIS §4.11, 04_TEKNIK §6A).
9. **Test cihazı:** Redmi Note 13 Pro **4G (Helio G99-Ultra)** → *taban kademe*. Oyun senin telefonunda 30 FPS'te akıcı çalışmak zorunda; orta ve yüksek kademeler bütçe hesabı ve Firebase Test Lab ile doğrulanacak (04_TEKNIK §2–3).
10. **Bilgisayar kısmen yeterli:** Kodlama burada; ağır işler güçlü bir bilgisayarda ya da bulutta (04_TEKNIK §12).

## Belgeler

| Dosya | İçerik |
|---|---|
| [01_GOW2_ANALIZ.md](01_GOW2_ANALIZ.md) | GoW2 neden iyi; alacaklarımız, uyarlayacaklarımız, kaçınacaklarımız |
| [02_HIKAYE.md](02_HIKAYE.md) | Evren, karakterler, açılış sinematiği, 3 perde / 11 bölüm, sözlük |
| [03_OYNANIS.md](03_OYNANIS.md) | Kontroller, dövüş, silahlar ve güçlendirme, vahşet, düşmanlar, boss'lar, bulmacalar |
| [04_TEKNIK.md](04_TEKNIK.md) | Motor, cihaz kademeleri, bütçeler, ısınma/kasma önleme, parçalama sistemi, bilgisayar ve build düzeni |
| [05_URETIM.md](05_URETIM.md) | Kim ne yapar, ücretsiz kaynaklar, fazlar, riskler, Faz 0 görevleri |

## Gerçekçilik notu

- **Grafik:** Senin telefonunda (Helio G99) bile GoW2'den (PS2) belirgin şekilde iyi grafik mümkün; orta ve yüksek kademelerde çok daha iyisi. Asıl sınır ham güç değil, ısınma ve bellek bant genişliği.
- **En büyük üç darboğaz:**
  1. Sıfır bütçeyle sanat varlığı (model, animasyon, müzik, ses).
  2. Geliştirme bilgisayarı: 2 çekirdekli i5-7200U, tümleşik grafik, ~40 GB boş disk.
  3. Tek test cihazının taban kademede olması.

## Açık sorular

1. **Build için kullanabileceğin güçlü bir bilgisayar var mı?** Varsa işlemcisi, ekran kartı, RAM'i ve boş diski ne; ne sıklıkla erişebiliyorsun? Yoksa B planı: GitHub Actions ile bulutta build.
2. **Disk temizliği:** Hangi kalemler silinsin? (Liste oturumda verildi; onayın olmadan hiçbir şey silinmez.)
3. **Blender** kurulsun mu? (Ücretsiz; model işlerini ve parçalama hazırlığını scriptle ben yaparım.)

## Sıradaki adım
**Faz 0 — Teknik deneme** (2–3 hafta): Unity projesini kurup graybox arenayla senin telefonunda gerçek performans bütçelerini ölçmek; parçalama maliyetini de ilk günden ölçmek (görev listesi: 05_URETIM §7).
