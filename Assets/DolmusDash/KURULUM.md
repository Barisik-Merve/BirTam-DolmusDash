# Dolmuş Dash: Kurulum ve Kullanım

**Proje #42 · Merve Barışık · BMU1421 Dijital Oyun Tasarımı**

Trafikte sür, para üstünü yetiştir. Hyper-casual, çift dikkat, mobil (dikey).

---

## 1. Kurulum (5 dakika)

1. **Unity Hub**'ı aç, **New project**'e bas.
2. Şablon olarak **Universal 2D** seç. Unity 6 (6000.3) kullan, projeye `DolmusDash` adını ver ve **Create**'e bas.
3. Proje açılınca iki yoldan birini seç:
   - **Kolay yol:** `DolmusDash.unitypackage` dosyasını Unity penceresine sürükle ve **Import**'a bas.
   - **ZIP ile:** `DolmusDash_Unity.zip` dosyasını aç. İçindeki `Assets/DolmusDash` klasörünü projenin `Assets` klasörüne kopyala.
4. Unity'nin üst menüsünde **Dolmuş Dash → 1) Sahneyi Kur ve Aç**'a tıkla.
5. **Game** penceresinin üstündeki çözünürlük menüsünden dikey bir boyut seç, örneğin **1080x1920 Portrait**. Listede yoksa **+** ile ekle.
6. **Play**'e bas. 🎉

> Resim ya da ses dosyası gerekmez. Bütün görseller ve sesler kodla üretilir.

## 2. Kontroller

| | Telefonda | Bilgisayarda (test) |
|---|---|---|
| Şerit değiştir | Alt yarıda sola/sağa kaydır | ← → veya A / D |
| Para seç | Paraya dokun | 1 · 2 · 3 · 4 · 5 (1, 5, 10, 20, 50 TL) |
| Geri al | GERİ AL | Backspace |
| Para üstünü ver | VER | Enter |
| Mola | II | Esc / P |
| Başla / tekrar | BAŞLA / TEKRAR | Space |

Fareyle yolun üstünde sürükleyerek de şerit değiştirebilirsin.

## 3. Oyunun kuralları

- Dolmuş kendiliğinden ilerler. Yol 3 şeritlidir.
- **Araca çarparsan** 1 kalp gider, seri sıfırlanır ve dolmuş 1,5 saniye yanıp söner (bu sürede trafik sana zarar vermez). Son kalp giderse oyun biter. Araç gelmeden önce o şeritte **kırmızı uyarı oku** yanıp söner. Araç senin şeridine geliyorsa **korna** da çalar.
- **Sağ şeritte el kaldıran yolcunun** üstünden geçersen dolmuşa biner. Ardından neyi ödediğini söyler ("Bir tam!") ve banknot uzatır.
- Üst yarıdaki paralarla **üstünü topla** ve **VER**'e bas. Yolcunun **sabır çubuğu** bitmeden vermelisin.
- **Çukura** girersen dolmuş sarsılır ve seçtiğin paralar dağılır.
- Yanlış verirsen ya da sabır biterse de 1 kalp gider. Kaza, yanlış para üstü ve sabır bitmesi aynı kalpleri paylaşır; **3 kalp** biterse oyun biter. Hatlarda her kalp kaybı 1 hata sayılır (0 hata 3 yıldız, 1 hata 2 yıldız).
- "Üstü kalsın!" diyen yolcu para ve puan verir ama hat hedefine sayılmaz; hedefe sadece doğru verdiğin para üstleri sayılır.
- Her seferin ilk yolcusunda ipucu çıkar: sağ şeritte değilsen "Sağa kaydır, yolcuyu al", ilk ödemede de gerçek tutarlarla örnek (ör. "50+20 seç → VER").
- Yolcu tipleri: **Teyze** (daha sabırlı), **Öğrenci**, **Acelesi var** (sabrı kısa ama doğru verirsen +10 bonus).
- Yolda toplananlar: **Simit** +5 puan · **Çay** 4 saniye ağır çekim · **Kalp** +1 can.
- Bir arabadan son anda başka şeride kaçarsan **"Kıl payı!"** +3 puan.
- Doğru verdiğin her ücret **kasaya** girer. Oyun sonunda kasa, yolcu sayısı, mesafe ve unvanın (Çırak → Kalfa → Usta → Dolmuş Efsanesi) gösterilir.
- Oyun 3-2-1 geri sayımla başlar. Aşama ilerledikçe gün akşama ve geceye döner, farlar ve sokak lambaları yanar.

**Puan:**

| Olay | Puan |
|---|---|
| Her 100 metre | +1 |
| Doğru para üstü | +10 |
| 3 saniye içinde verirsen | +5 |
| 5 doğru üst üste | Seri: bütün puanlar x2 |
| "Üstü kalsın!" diyen yolcu | +15 |

**Zorluk aşamaları:**

| Aşama | Süre | Ne değişir? |
|---|---|---|
| 1 · Isınma (sabah) | 0–30 sn | Yavaş akış, seyrek araç, yalnızca "Bir tam!" |
| 2 · Alışma (öğle) | 30–60 sn | Öğrenci bileti, çukurlar, otobüs ve kamyonlar, çay ve kalp |
| 3 · Baskı (ikindi) | 60–90 sn | Şerit değiştiren araçlar, ikili ödemeler |
| 4 · Akşam Trafiği (akşam) | 90–120 sn | Yan yana iki araç, hava kararmaya başlar, yağmur ihtimali |
| 5 · Gece (gece) | 120–160 sn | Aynı anda iki yolcu, farlar ve sokak lambaları |
| 6 · Gece Yarısı | 160–200 sn | Çevirme, kaza ve polis daha sık, en karanlık an, hız biraz daha artar |
| 7 · Şafak | 200–250 sn | Üç kişilik büyük ödemeler (90 TL, 80 TL), yağmur diner, hava aydınlanır |
| 8 · Efsane (yeni gün) | 250 sn+ | En yüksek hız, en yoğun trafik, en kısa sabır |


## Ana menü ve ilerleme

- **HATLAR:** 4 şehir hattı var: Kızılay–Ulus, Kadıköy–Moda, Konak–Karşıyaka (yağmurlu) ve Tatvan–Bitlis (geceden başlar). Her hatta belirli sayıda yolcuya doğru para üstü vermen gerekir. Hatasız bitirirsen 3 yıldız, 1 hatayla 2 yıldız, daha fazla hatayla 1 yıldız alırsın. Bir hattan yıldız alınca sıradaki hattın kilidi açılır.
- **SERBEST SEFER:** Sonsuz mod. Sabah başlar, gece biter. En yüksek skor kaydedilir.
- **GARAJ:** Her turda kasaya giren para cüzdana eklenir. Cüzdanla 6 dolmuş renginden birini ve şu 4 kalıcı yükseltmeyi alabilirsin: sabırlı yolcular, yedek kalp, simit mıknatısı, büyük demlik.
- **GÖREVLER:** Her gün 3 yeni görev gelir. Tamamladığında ödül cüzdana eklenir.
- **AYARLAR:** Ses ve titreşimi açıp kapatabilir, ilerlemeyi sıfırlayabilirsin.

## Yoldaki olaylar

- **Polis çevirmesi:** İki şerit dubalarla kapanır. Açık kalan şeride geç.
- **Kaza yapmış araç:** Dumanı tüten araç olduğu yerde durur. O şeritten uzak dur.
- **"Müsait bir yerde!":** Yeşil DURAK alanından geçersen +15 puan alırsın. Kaçırırsan serin bozulur.
- **Sirenli polis:** Polis arabası şerit değiştirir. Sinyaline dikkat et.
- **Yağmur:** Yol kayganlaşır (dolmuş daha geç döner) ve çukurların yerini su birikintileri alır.

## Sunum için editör menüsü

- **Dolmuş Dash → 5) Sunum İçin +2000 TL Ekle:** Garajı göstermek için cüzdana para ekler.
- **Dolmuş Dash → 6) Sunum İçin Tüm Hatları Aç:** Bütün hatların kilidini açar.
- **Dolmuş Dash → 4) Tüm İlerlemeyi Sıfırla:** Her şeyi sıfırlar. (Onay sorar.)

## Kayıt ve test menüsü (Dolmuş Dash → Test)

- **Test Kaydını Aç / Kapat:** Açıkken Play modunda gerçek kayıt (cüzdan, yıldızlar, görevler, rekor) hiç değişmez; oyun ayrı bir TEST kaydı kullanır ve ana menünün sol üstünde kırmızı **TEST KAYDI** yazar. Sunumdan önce **kapat**.
- **Test Kaydını Sıfırla:** Sadece test kaydını siler.
- **Güncel Kaydı Tarihli Yedekle:** Gerçek kaydı proje klasörüne `DolmusDash_Kayit_tarih_saat.txt` olarak yazar. Hiçbir dosyanın üzerine yazmaz. Unity her açıldığında da bir kez otomatik tarihli kopya alır (sadece okur).
- **Yedekten Geri Yükle (onaylı):** Bir yedek dosyası seçtirir, içeriğini gösterir ve sen onaylamadan hiçbir şeyi değiştirmez. Değiştirmeden önce mevcut kaydın kopyasını alır. Otomatik geri yükleme yoktur.
- **SampleScene'i Derleme Listesinden Çıkar:** Sahne dosyasını silmez, sadece derleme listesinden çıkarır.

## 4. Dosyalar ne işe yarıyor?

| Dosya | Görevi |
|---|---|
| `DolmusDashBootstrap.cs` | Sahnedeki tek bileşen. Play'e basınca her şeyi kurar. |
| `GameManager.cs` | Oyunun beyni: menü / oyun / mola / bitti durumları. |
| `LaneController.cs` | Dolmuşun şerit değiştirmesi, eğilmesi ve kaza animasyonu. |
| `InputReader.cs` | Kaydırma, dokunma ve klavye girdileri. |
| `TrafficSpawner.cs` | Araç, çukur ve yolcu üretimi, çarpışmalar ve nesne havuzu. |
| `RoadScroller.cs` | Kayan yol çizgileri, kaldırım ve ağaçlar (hız hissi). |
| `FareSystem.cs` | Yolcu sırası, ücretler, sabır ve doğru/yanlış kontrolü. |
| `ChangeTrayUI.cs` | Üst yarıdaki para tepsisi arayüzü. |
| `ScoreManager.cs` | Puan, seri, kalpler, mesafe ve en iyi skor. |
| `DifficultyManager.cs` | Süreye göre hız, yoğunluk ve aşamalar. |
| `FeedbackManager.cs` | Kodla üretilen sesler, titreşim, ekran sarsıntısı ve uçan yazılar. |
| `HudUI.cs` | Üst çubuk, ana menü, mola ve oyun sonu ekranları. |
| `UIPunch.cs` | Butonlara basınca küçülüp büyüme animasyonu. |
| `Progression.cs` | Kayıt, cüzdan, hatlar, garaj ve günlük görevler. |
| `MenuUI.cs` | Ana menü, hatlar, garaj, görevler ve ayarlar ekranları. |
| `Weather.cs` | Yağmur ve ıslak yol. |
| `WorldFX.cs` | Kıvılcım, duman, toz, su sıçraması, parıltı ve hız çizgileri. |
| `GameConfig.cs` | Bütün denge değerleri (ScriptableObject). |
| `SpriteFactory.cs` / `UIFactory.cs` / `Palette.cs` | Görselleri ve arayüzü kodla çizen yardımcılar. |
| `Editor/DolmusDashSetup.cs` | "Dolmuş Dash" menüsü: tek tıkla sahne kurulumu. |

## 5. Dengeyi ayarlamak

**Dolmuş Dash → 2) Ayar Dosyası Oluştur**'a tıkla. Açılan `DolmusDashConfig` dosyasında hızı, ücretleri, sabır süresini, puanları ve aşama sürelerini **kodu değiştirmeden** Inspector'dan ayarlayabilirsin.

## 6. Telefona yükleme (Android)

1. **File → Build Profiles**'ı (eski sürümlerde Build Settings) aç, **Android**'i seç ve **Switch Platform**'a bas.
2. Telefonu USB ile bağla. Telefonda *Geliştirici seçenekleri → USB hata ayıklama* açık olmalı.
3. **Build And Run**'a bas.

Ekran yönü kurulum menüsü tarafından zaten **dikey** yapılmıştır.

## 7. Sorun çıkarsa

- **Her şey karanlık ya da siyah görünüyor:** Sahneye *Light 2D → Global Light 2D* ekle. Oyun normalde bunu kendisi ekler.
- **Butonlara tıklanmıyor:** Sahnede tek bir *EventSystem* olmalı. Fazlasını sil.
- **"Input System" uyarısı çıkıyor:** *Edit → Project Settings → Player → Active Input Handling*'i **Both** yap.
- **Ekran yatay ve garip görünüyor:** Game penceresinden dikey bir çözünürlük seç (1. bölüm, 5. adım).
