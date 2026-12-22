<div align="center">

# 🚐 Bir Tam!

### Gözün yolda, aklın para üstünde!

**Dolmuş Dash · Proje #42** — Trafikte sürerken bir yandan para üstü verdiğin, çift dikkat gerektiren hyper-casual mobil oyun.

![Unity](https://img.shields.io/badge/Unity-6000.3.25f1%20(6.3%20LTS)-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-.NET-239120?logo=csharp)
![URP](https://img.shields.io/badge/Render-Universal%202D%20(URP)-blue)
![Platform](https://img.shields.io/badge/Hedef-Android%20%C2%B7%20dikey-3DDC84?logo=android&logoColor=white)
![Ders](https://img.shields.io/badge/BMU1421-Dijital%20Oyun%20Tasar%C4%B1m%C4%B1-F4B92B)
[![Lisans: MIT](https://img.shields.io/badge/Lisans-MIT-green.svg)](LICENSE)

<img src="Docs/Ekran/1_ana_menu.jpg" width="200" alt="Ana menü"> <img src="Docs/Ekran/2_odeme_hesap_modu.jpg" width="200" alt="Ödeme anı ve hesap modu"> <img src="Docs/Ekran/3_gece_tatvan_bitlis.jpg" width="200" alt="Gece, Tatvan–Bitlis hattı"> <img src="Docs/Ekran/4_hat_tamamlandi.jpg" width="200" alt="Hat tamamlandı ekranı">

<sub>Unity Editör'den alınmış gerçek oyun ekranları (1080×1920): ana menü · ödeme anı ve hesap modu · gece, Tatvan–Bitlis · hat sonu</sub>

</div>

---

## İçindekiler

- [Oyun hakkında](#oyun-hakkında)
- [Nasıl oynanır?](#nasıl-oynanır)
- [Özellikler](#özellikler)
- [Kurulum ve çalıştırma](#kurulum-ve-çalıştırma)
- [Proje yapısı](#proje-yapısı)
- [Mimari](#mimari)
- [Oyun dengesi (sayılar)](#oyun-dengesi-sayılar)
- [Belgeler](#belgeler)
- [Sürüm geçmişi](#sürüm-geçmişi)
- [Bilinen eksikler ve yol haritası](#bilinen-eksikler-ve-yol-haritası)
- [Lisans ve teşekkür](#lisans-ve-teşekkür)

## Oyun hakkında

Bir dolmuş şoförüsün. Ekranın alt yarısında üç şeritli trafikte kaza yapmadan ilerlersin; üst yarısında yolcu parayı uzatır (“Bir tam!”, “İki öğrenci!”) ve **direksiyonu bırakmadan** doğru para üstünü seçip vermen gerekir.

> **Büküm:** Trafikte sürerken bir yandan para üstü veriyorsun. İki dikkat katmanı aynı anda — tek görev hayatta kalmak değil.

| | |
|---|---|
| **Tür** | Sonsuz akış / şerit kaçma + hızlı hesap (hyper-casual, çift dikkat ★★) |
| **Platform** | Android, dikey ekran (1080×1920) — demo Unity Editör'de |
| **Oturum** | Bir hat 1–2 dk, serbest sefer 2–5 dk |
| **Motor** | Unity 6000.3.25f1, Universal 2D (URP), Input System |
| **Ders** | BMU1421 Dijital Oyun Tasarımı · Bitlis Eren Üniversitesi · 2026-2027 Güz |
| **Geliştirici** | Merve Barışık |

## Nasıl oynanır?

1. **Sür:** Kırmızı uyarı okları araç gelmeden 0,6 sn önce belirir; kendi şeridindeyse korna çalar. Kaydırarak şerit değiştir.
2. **Hesapla:** Yolcu 50, 100 ya da 200 TL uzatır. Ücret 30 TL (tam) veya 20 TL (öğrenci).
3. **Ver:** Bozuk paralara/banknotlara dokun, toplamı tuttur, **VER**'e bas. 3 saniyede verirsen bonus!
4. **Hayatta kal:** 3 kalbin var. Çarpınca 1 kalp gider ve 1,5 sn korunursun; oyun hemen bitmez.

| Eylem | Klavye | Dokunmatik |
|---|---|---|
| Şerit değiştir | `A` / `←`, `D` / `→` | Yolda sola / sağa kaydır |
| Fren | `S` / `↓` basılı tut | **FREN** düğmesi ya da aşağı kaydırıp tut |
| Para seç | `1`=1 TL · `2`=5 · `3`=10 · `4`=20 · `5`=50 TL | Paraya dokun |
| Geri al / Ver | `Backspace` / `Enter` | **Geri al** / **VER** |
| Duraklat / devam | `P`, `Esc` / `P`, `Esc`, `Space` | Duraklat düğmesi / **DEVAM** |
| Serbest sefer başlat | `Space` (menüde) | **SERBEST SEFER** |

## Özellikler

- 🚦 **Çift dikkat oynanışı:** alt %58 yol, üst %42 para üstü masası; iki görev aynı anda.
- 🧮 **Hesap modu:** yolcu ödeme yaparken hız ×0,8, trafik aralığı ×1,7 — yük hafifler ama yol durmaz.
- 🛑 **Fren:** 2,5 sn enerji, 5 sn'de dolar; stratejik bir kaynak.
- 🗺️ **4 hat:** Ankara Kızılay–Ulus · İstanbul Kadıköy–Moda · İzmir Konak–Karşıyaka (yağmur) · Bitlis Tatvan–Bitlis (gece). Hata sayısına göre 1–3 yıldız.
- 📈 **8 aşamalı serbest sefer:** Isınma → Alışma → Baskı → Akşam Trafiği → Gece → Gece Yarısı → Şafak → Efsane.
- 👵 **Yolcu tipleri:** normal, öğrenci, teyze (sabırlı), aceleci (sabırsız ama bonuslu), “İnecek var!” yolcuları.
- 🌧️ **Hava ve gün döngüsü:** sabahtan geceye ışık değişimi, yağmurda kaygan yol ve su birikintileri.
- 🔧 **Garaj:** 6 dolmuş görünümü ve 4 yükseltme (Sabırlı Yolcular, Yedek Kalp, Simit Mıknatısı, Büyük Demlik).
- 🎯 **Günlük görevler:** 10 görevlik havuzdan her gün 3 görev.
- 🔊 **Sıfır harici varlık:** tüm sprite'lar koddan çizilir, tüm sesler koddan sentezlenir.
- 📱 **Mobil uyum:** güvenli alan (çentik) desteği, odak kaybında otomatik duraklama, titreşim.

## Kurulum ve çalıştırma

**Gereksinimler:** Unity Hub ve **Unity 6000.3.25f1** (Unity 6.3 LTS). Android modülü yalnızca telefon derlemesi için gerekir.

```bash
git clone https://github.com/Barisik-Merve/BirTam-DolmusDash.git
```

1. Unity Hub → **Add** → klonladığın klasörü seç (ilk açılışta `Library` oluşturulur, birkaç dakika sürebilir).
2. `Assets/DolmusDash/Scenes/DolmusDash.unity` sahnesini aç.
3. Game görünümünü **1080×1920 (dikey)** yap ve **Play**'e bas.

**Windows derlemesi:** Unity menüsünden `Dolmuş Dash → Teslim İçin Windows Derlemesi Al (.exe)` → `Build/Windows/BirTam.exe` (450×800 dikey pencere). Proje ayarları derlemeden sonra eski hâline döner.

Sahne tamamen koddan kurulur (`DolmusDashBootstrap`); hiçbir prefab ya da sürükle-bırak bağlantısı gerekmez. Ayrıntılı kurulum notları: [`Assets/DolmusDash/KURULUM.md`](Assets/DolmusDash/KURULUM.md).

### Editör menüsü: `Dolmuş Dash`

| Menü | Ne yapar? |
|---|---|
| 1) Sahneyi Kur ve Aç · 2) Ayar Dosyası Oluştur | Sahneyi ve `GameConfig` ayar dosyasını hazırlar |
| 3) En İyi Skoru Sıfırla · 4) Tüm İlerlemeyi Sıfırla | Kaydı sıfırlar (dikkatli kullan) |
| 5) Sunum İçin +2000 TL Ekle · 6) Sunum İçin Tüm Hatları Aç | Demo için garajı ve hatları açar |
| Sunum İçin Ekran Görüntüsü Kaydet (PNG) | `Sunum_Ekran/` klasörüne 1080×1920 görüntü kaydeder |
| Test → Test Kaydını Aç / Kapat / Sıfırla | Gerçek ilerlemeye dokunmadan ayrı bir `_TEST` kaydıyla dener |
| Test → Güncel Kaydı Tarihli Yedekle / Yedekten Geri Yükle (onaylı) | İlerlemeyi dosyaya yedekler; geri yükleme onay penceresi ister |
| Test → Senaryo: Tek Hata + Bahşiş + Hat Sonu | Hat sonu ekranını hızlıca sınar |

## Proje yapısı

```
Assets/DolmusDash/
├── DolmusDashConfig.asset      # Tüm denge değerleri (GameConfig ScriptableObject)
├── KURULUM.md
├── Editor/DolmusDashSetup.cs   # Editör menüsü: test kaydı, yedek, senaryo, ekran görüntüsü
├── Editor/DolmusDashBuild.cs   # Teslim için Windows derlemesi ve çalıştırma kontrolü
├── Scenes/DolmusDash.unity     # Tek sahne (derleme listesindeki tek sahne)
└── Scripts/
    ├── DolmusDashBootstrap.cs  # Sahneyi koddan kurar
    ├── GameManager.cs          # Oyun akışı, hatlar, aşama geçişleri, sefer sonu
    ├── DifficultyManager.cs    # 8 aşama, hız/trafik/sabır eğrileri
    ├── TrafficSpawner.cs       # Araçlar, engeller, toplanabilirler, uyarı okları
    ├── LaneController.cs       # Şerit hareketi, fren, çarpışma
    ├── FareSystem.cs           # Yolcular, ücretler, para üstü kontrolü
    ├── ChangeTrayUI.cs         # Para üstü masası (paralar, VER, geri al, ipucu)
    ├── HudUI.cs · MenuUI.cs    # Oyun içi gösterge ve menüler (garaj, görevler, ayarlar)
    ├── ScoreManager.cs         # Puan, seri ×2, kıl payı
    ├── Progression.cs          # Kayıt (PlayerPrefs + JSON), görevler, yükseltmeler
    ├── InputReader.cs          # Klavye + dokunmatik, kaydırma/dokunma ayrımı
    ├── BrakeButton.cs          # Çok parmaklı fren düğmesi
    ├── Weather.cs · WorldFX.cs # Yağmur, gece, ışık ve efektler
    ├── FeedbackManager.cs      # Sentez sesler, titreşim, uçan yazılar
    ├── SpriteFactory.cs        # Koddan SDF sprite çizimi
    └── RoadScroller.cs · WorldLayout.cs · UIFactory.cs · UIPunch.cs · Palette.cs
Docs/
├── GDD/   BMU1421_23080410015_GDD.pdf   # Oyun Tasarım Dokümanı
├── Sunum/ BMU1421_23080410015_Sunum.pdf # 17 slaytlık sunum
├── Rapor/ BMU1421_23080410015_Rapor.pdf # Dönem projesi raporu
└── Ekran/                               # README görselleri
```

## Mimari

```mermaid
flowchart LR
    B[DolmusDashBootstrap] --> GM[GameManager]
    GM --> DM[DifficultyManager]
    GM --> TS[TrafficSpawner]
    GM --> LC[LaneController]
    GM --> FS[FareSystem]
    IR[InputReader] --> LC
    IR --> CT[ChangeTrayUI]
    CT --> FS
    FS --> SM[ScoreManager]
    LC --> SM
    GM --> HUD[HudUI]
    GM --> PR[Progression]
    CFG[(GameConfig<br/>ScriptableObject)] -.-> GM
    PR -.-> PP[(PlayerPrefs JSON)]
```

- **Kod ve veri ayrımı:** denge değerleri `GameConfig` ScriptableObject'inde; kodu değiştirmeden ayarlanabilir.
- **Kayıt:** `PlayerPrefs` içinde JSON (`DolmusDash_Save`, `DolmusDash_Best`). Editörde test kaydı `_TEST` son ekiyle ayrı tutulur.
- **Giriş:** `ENABLE_INPUT_SYSTEM` / `ENABLE_LEGACY_INPUT_MANAGER` ile iki giriş sisteminde de derlenir.

## Oyun dengesi (sayılar)

| Değer | Sayı | Neden |
|---|---|---|
| Hız | 5 → 11 birim/sn (180 sn'de), 6. aşamadan sonra +1,5 | Yavaş başlangıç öğretir, sonra baskı artar |
| Araç aralığı | 1,6 → 0,75 sn (1. aşamada ×1,3 seyrek) | İlk dakikada yalnızca mekaniği öğren |
| Uyarı oku | 0,6 sn önceden | Tepki süresi ile adalet dengesi |
| Yolcu sabrı | 9 → 6 sn (8 aşamaya yayılır) | Para üstü ortalama 3–5 sn sürer; kalan süre yola bakmak için |
| Ücretler | 30 TL tam, 20 TL öğrenci; paralar 1-5-10-20-50 | Hepsi 5'in katı, hesap 2–3 adımda biter |
| Puan | 100 m'de 1, doğru ödeme +10, 3 sn içinde +5, 5 seri → ×2 | Hız ve doğruluk birlikte ödüllenir |
| Kalp | 3 kalp, çarpınca 1,5 sn koruma | Tek hata turu bitirmesin |
| Fren | Hız %40, 2,5 sn enerji, 5 sn dolum | Bir hesaba yeter, sürekli kullanılamaz |

## Belgeler

- 📄 [Oyun Tasarım Dokümanı (GDD)](Docs/GDD/BMU1421_23080410015_GDD.pdf)
- 📊 [Sunum (17 slayt)](Docs/Sunum/BMU1421_23080410015_Sunum.pdf)
- 📘 [Dönem Projesi Raporu](Docs/Rapor/BMU1421_23080410015_Rapor.pdf)

## Sürüm geçmişi

| Sürüm | Tarih | Değişiklik |
|---|---|---|
| 0.1 | 08.12.2026 | İlk oynanabilir sürüm: sürüş + para üstü |
| 0.2 | 09.12.2026 | Hatlar, garaj, günlük görevler, olaylar, yeni arayüz |
| 0.3 | 09.12.2026 | Fren ve hesap modu (hesap yaparken yol çok zordu) |
| 0.4 | 11.12.2026 | 4 aşama yerine 8 aşama |
| 0.5 | 15.12.2026 | Kalp sistemi + 1,5 sn koruma; bahşiş hedefe sayılmıyor; sabır düzeltmesi; öğretici ipuçları; güvenli alan; fren parmak takibi |
| 1.0 | 15.12.2026 | “Bir Tam!” başlığı, sunum ekran görüntüsü aracı, test senaryosu menüsü |
| 1.0.1 | 22.12.2026 | GDD, sunum PDF'i ve README eklendi |
| 1.1 | 22.12.2026 | Teslim için Windows derlemesi menüsü (`Dolmuş Dash → Teslim İçin Windows Derlemesi Al`), çalıştırma kontrolü; dönem projesi raporu, düzeltilmiş sunum |
| 1.1.1 | 22.12.2026 | MIT lisansı (LICENSE) ve üçüncü taraf lisans notları eklendi |

## Bilinen eksikler ve yol haritası

- [x] Windows (.exe) derlemesi (0 hata, açılış 1,3 sn)
- [ ] Android (APK) derlemesi ve gerçek telefonda dokunmatik/titreşim testi
- [ ] Bağımsız oyuncu testi (GDD Ek A)
- [ ] Müzik ve ses seviyesi ayarı
- [ ] Erişilebilirlik: yazı boyutu seçeneği

## Lisans ve teşekkür

- Bu projenin kodu **[MIT Lisansı](LICENSE)** ile yayınlanmıştır © 2026 Merve Barışık. Kodu, telif satırını ve lisans metnini koruyarak kullanabilir, değiştirebilir ve paylaşabilirsiniz.
- Proje, **BMU1421 Dijital Oyun Tasarımı** dersi için hazırlanmış bir öğrenci projesidir. Ders ödevi olarak başkası adına teslim edilmesi lisansla değil, üniversitenin akademik dürüstlük kurallarıyla ilgilidir; lütfen yapmayın.
- Harici model, doku, ses veya müzik kullanılmadı. Yazı tipi Unity'nin yerleşik `LegacyRuntime.ttf` fontudur; Input System ve URP paketleri Unity Companion License kapsamındadır.
- Kod, sunum ve belgeler **Claude (Anthropic)** yapay zekâ desteğiyle yazıldı; tasarım kararları, yönlendirme ve testler geliştiriciye aittir. Ayrıntılar GDD'nin lisans kaydındadır.

---

<div align="center">

**Merve Barışık** · Bitlis Eren Üniversitesi Bilgisayar Mühendisliği · [@Barisik-Merve](https://github.com/Barisik-Merve)

</div>
