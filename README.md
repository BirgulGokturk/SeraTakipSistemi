# 🌱 Sera Ekim ve Bakım Takip Sistemi

Nesne Tabanlı Programlama (YMH219) dersi dönem projesi.
Seraların, ekimlerin, bakım işlemlerinin (sulama, gübreleme, ilaçlama, budama), ortam ölçümlerinin, hasatların ve malzeme stoklarının takibi için geliştirilen, yapay zekâ destekli Windows masaüstü uygulaması.

**Hazırlayan:** Birgül Göktürk - 250541094

📄 **Proje raporu:** [docs/Proje_Raporu.pdf](docs/Proje_Raporu.pdf) ([Word](docs/Proje_Raporu.docx))

💾 **Kurulum dosyası (setup.exe):** [Releases → SeraTakip-Kurulum-1.0.0.exe](https://github.com/BirgulGokturk/SeraTakipSistemi/releases/latest)

| Açılış ekranı | Gösterge paneli |
|---|---|
| ![Açılış ekranı](docs/ekran-goruntuleri/karsilama.png) | ![Gösterge paneli](docs/ekran-goruntuleri/gosterge-paneli.png) |

## Özellikler

- [x] Katmanlı mimari (Entities, DataAccess, Business, UI)
- [x] SQLite veritabanı, EF Core migration ve ilk açılışta otomatik oluşturulan örnek veriler
- [x] Sera temasına uygun yeşil arayüz: sol menü, ekran başlıkları, kartlara ayrılmış alanlar, durum çubuğu
- [x] Açılış (karşılama) ekranı: veritabanını arka planda hazırlar, günün kısa özetini gösterir; "Uygulamaya giriş" ve "Çıkış" düğmeleri
- [x] Gösterge paneli (sabit ölçülü düzen, pencere boyutuyla esnemez): özet kutucukları, bugünün işleri (tek tıkla "Yapıldı"), sıcaklık/nem grafiği, sera durumu ve yaklaşan hasatlar
- [x] 9 tablo için liste + form ekranları: ekle / güncelle / sil, gruplu ve zorunlu alanları işaretli formlar, hızlı filtreler, arama
- [x] Kaydedilmemiş değişiklik uyarısı, form içinde hata mesajları, klavye kısayolları (Ctrl+N, Ctrl+S, Esc, Delete, F5)
- [x] Bakım "yapıldı" olarak kaydedilince kullanılan malzemenin stoktan otomatik düşülmesi (stok yetmezse uyarı; geri alınınca iade)
- [x] Gecikmiş bakımların, kritik stokların ve uygun olmayan ortam koşullarının renkli etiketlerle vurgulanması
- [x] Excel'e aktarma ve yazdırma önizlemesi
- [x] Bakım takvimi (SchedulerControl): aylık / haftalık / liste görünümü, sürükle-bırak ile tarih değiştirme, takvimden bakım planlama ve "yapıldı" işaretleme
- [x] Raporlar ve analiz: dönem seçimi, hasat ve bakım durumu grafikleri, özet göstergeler
- [x] Yazdırılabilir raporlar (XtraReports): bakım, hasat ve stok raporu; önizleme, yazdırma, PDF olarak kaydetme ([örnek çıktılar](docs/ornek-ciktilar))
- [x] Yapay zekâ destekli **Sera Asistanı** (Google Gemini API): kayıtlar hakkında Türkçe soru-cevap ve günlük özet
- [x] Inno Setup ile Türkçe kurulum sihirbazı (setup.exe): lisans ve bilgi sayfaları, kısayollar, kaldırıcı

| Bakım takvimi | Sera Asistanı |
|---|---|
| ![Bakım takvimi](docs/ekran-goruntuleri/bakim-takvimi.png) | ![Sera Asistanı](docs/ekran-goruntuleri/sera-asistani.png) |
| **Raporlar ve analiz** | **Bakım planı** |
| ![Raporlar](docs/ekran-goruntuleri/raporlar.png) | ![Bakım planı](docs/ekran-goruntuleri/bakim-plani.png) |

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, .NET 10, Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz bileşenleri | DevExpress WinForms 26.1 |
| Veritabanı | SQLite |
| Veri erişimi | Entity Framework Core 10 (Code First + migration) |
| Yapay zekâ | Google Gemini API (`gemini-3.5-flash-lite`) |
| Anahtar saklama | Windows DPAPI (`System.Security.Cryptography.ProtectedData`) |
| Kurulum | Inno Setup 6 |
| Sürüm kontrolü | Git, GitHub |

## Gereksinimler

- Windows 10 veya 11 (64 bit)
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü)
- .NET 10 SDK
- DevExpress 26.1 WinForms (deneme veya lisanslı). DevExpress paketleri, kurulumla gelen yerel NuGet kaynağından (`DevExpress 26.1 Local`) yüklenir.
- Sera Asistanı için internet bağlantısı ve ücretsiz bir Google Gemini API anahtarı (isteğe bağlı; uygulamanın geri kalanı anahtarsız çalışır)

## Çalıştırma

1. Repoyu klonlayın.
2. `SeraTakip.slnx` dosyasını Visual Studio 2026 ile açın (**File → Open → Project/Solution**). Klasörü "Open Folder" ile açmayın; o görünümde F5 uygulamayı yanlış başlatır ve uygulama hemen kapanır.
3. Çözüm Gezgini'nde **SeraTakip.UI** projesine sağ tıklayıp **Set as Startup Project** seçin ve **F5** ile çalıştırın.

Uygulama ilk açılışta veritabanını kendisi oluşturur ve örnek verileri ekler. Örnek verilerin tarihleri ilk açılış gününe göre hesaplanır.
Veritabanı dosyası `%LOCALAPPDATA%\SeraTakip\seratakip.db` konumundadır; sıfırlamak (örnek verileri bugünün tarihiyle yeniden oluşturmak) için uygulama kapalıyken bu dosyayı silmeniz yeterlidir.

## Sera Asistanı (yapay zekâ) ayarı

1. [Google AI Studio](https://aistudio.google.com/apikey) üzerinden ücretsiz bir Gemini API anahtarı alın.
2. Uygulamada **Sera Asistanı → Ayarlar** penceresini açın, anahtarı yapıştırın, isterseniz **Bağlantıyı test et** ile deneyin ve **Kaydet**'e basın.

Anahtar kod içinde ya da repoda tutulmaz: Windows DPAPI ile yalnızca sizin Windows hesabınızın çözebileceği biçimde şifrelenip `%LOCALAPPDATA%\SeraTakip\asistan.json` dosyasına yazılır.
Alternatif olarak anahtar `GEMINI_API_KEY` ortam değişkeniyle de verilebilir.
Asistana her soruyla birlikte gönderilen kayıt özeti, ekrandaki **Gönderilen veriler** düğmesiyle görülebilir; personelin telefon numarası gibi iletişim bilgileri gönderilmez.

## Kurulum dosyası (setup.exe)

Hazır kurulum dosyası **[Releases](https://github.com/BirgulGokturk/SeraTakipSistemi/releases/latest)** bölümündedir: `SeraTakip-Kurulum-1.0.0.exe` dosyasını indirip çalıştırmanız yeterlidir (.NET ayrıca kurulmaz).
Dosya 100 MB'a yakın olduğu için repoya değil, release'e eklenmiştir.

Kaynak koddan yeniden üretmek için (Inno Setup 6 gerekir: `winget install JRSoftware.InnoSetup`):

```powershell
powershell -ExecutionPolicy Bypass -File setup\derle.ps1
```

Betik uygulamayı .NET çalışma zamanıyla birlikte (self-contained, win-x64) yayımlar ve `setup\cikti\SeraTakip-Kurulum-1.0.0.exe` dosyasını oluşturur.
Kurulum sihirbazı sırasıyla karşılama, lisans koşulları, bilgiler, kurulum klasörü, masaüstü kısayolu ve özet sayfalarını gösterir. Kurulum yönetici izni istemez, uygulamayı kullanıcının program klasörüne kurar ve Windows'un "Uygulamalar" listesinden kaldırılabilir.
Kurulum adımlarının ekran görüntüleri [proje raporunun](docs/Proje_Raporu.pdf) 5. bölümündedir.

> Not: Proje DevExpress'in deneme (değerlendirme) sürümüyle geliştirilmiştir. Bu nedenle PDF raporlarda değerlendirme filigranı görünür ve derlenen kurulum dosyası yalnızca ders kapsamında tanıtım amaçlıdır.

## Proje yapısı

```
SeraTakip.slnx
├── src/
│   ├── SeraTakip.Entities     Tablo sınıfları, enum'lar ve doğrulama kuralları
│   ├── SeraTakip.DataAccess   DbContext, tablo ayarları, migration'lar, örnek veriler, generic repository
│   ├── SeraTakip.Business     Servisler (iş kuralları), özel hata sınıfları
│   │   └── YapayZeka          Gemini istemcisi, Sera Asistanı servisi, şifreli anahtar ayarları
│   └── SeraTakip.UI           DevExpress WinForms arayüzü
│       ├── Tema               Yeşil renk paleti, ikonlar, Türkçe DevExpress metinleri
│       ├── Kontroller         Kart, özet kutucuğu, tablo, sohbet akışı ve düğme yardımcıları
│       ├── Forms              Açılış ekranı, ana pencere, asistan ayarları ve gönderilen veriler pencereleri
│       ├── Moduller           Gösterge paneli, bakım takvimi, raporlar, Sera Asistanı ve tanımdan üretilen liste + form ekranları
│       └── Yazdirma           Ortak rapor şablonu (XtraReport) ve rapor tanımları
├── setup/                     Inno Setup betiği, lisans ve bilgi metinleri, kurulum görselleri, derle.ps1
└── docs/                      Proje raporu, veritabanı tasarımı, diyagramlar, ekran görüntüleri, örnek PDF çıktılar
```

Bağımlılık yönü: **UI → Business → DataAccess → Entities**. Arayüz veritabanına doğrudan erişmez.

![Katmanlı mimari](docs/diyagramlar/mimari.png)

## Veritabanı

9 tablo: `Seralar`, `BitkiTurleri`, `Ekimler`, `BakimTurleri`, `BakimKayitlari`, `Personeller`, `Malzemeler`, `OrtamOlcumleri`, `Hasatlar`.

Tablolar, ilişkiler ve silme kuralları için ER şeması: [docs/veritabani-tasarimi.md](docs/veritabani-tasarimi.md) · [ER diyagramı](docs/diyagramlar/er.png)

Model değiştiğinde yeni migration eklemek için (repo klasöründe):

```powershell
dotnet tool restore
dotnet dotnet-ef migrations add <MigrationAdi> --project src/SeraTakip.DataAccess --startup-project src/SeraTakip.DataAccess --output-dir Migrations
```

Migration'lar uygulama açılırken otomatik uygulanır.

## OOP kavramları nerede kullanıldı?

| Kavram | Projedeki karşılığı |
|---|---|
| Kalıtım | `BaseEntity` → `AdliEntity` → `Sera`, `BitkiTuru`, `BakimTuru`, `Malzeme`; `BakimKaydiRepository` → `EfRepository<BakimKaydi>` |
| Soyut sınıf, şablon metot | `BaseEntity.Dogrula()` akışı sabittir; kurallar alt sınıflardaki `DogrulamaKurallariniUygula()` içinde yazılır |
| Çok biçimlilik | Her tablo sınıfı `DogrulamaKurallariniUygula()`'yı, her servis `Iliskiler`'i kendine göre ezer (override) |
| Şablon metot (iş katmanı) | `KayitServisi<T>.Kaydet()` doğrular, sonra korumalı `Yaz()`'ı çağırır; `BakimKaydiServisi.Yaz()` bunu ezerek bakımı ve malzeme stoğunu tek işlemde (transaction) yazar |
| Arayüz | `IDogrulanabilir`, `IRepository<T>`, `IBakimKaydiRepository`, `IYapayZekaIstemcisi` |
| Generic yapılar | `IRepository<T>`, `EfRepository<T>`, `KayitServisi<T>` |
| Kapsülleme | `Ad`/`AdSoyad` boşlukları kırparak saklanır; `Malzeme.StokDus()` stoğun eksiye düşmesini, `BakimKaydi.Tamamla()` iptal edilmiş bakımın tamamlanmasını engeller; API anahtarı yalnızca `AsistanAyarlari` içinde şifreli tutulur |
| İstisna yönetimi | `GecersizVeriException`, `IsKuraliException`, `YapayZekaException`; arayüzde `try/catch` ve genel hata yakalayıcı |
| Koleksiyonlar ve LINQ | `ICollection<Ekim>`, `List<T>`, LINQ sorguları |
| Soyut sınıf (arayüzde) | `ModulKontrolu` her ekranın ortak başlığını ve olaylarını sağlar; `Yenile()` her ekranda ayrı yazılır |
| Çok biçimlilik (arayüzde) | `AlanTanimi` → `MetinAlani`, `SayiAlani`, `TarihAlani`, `IliskiAlani`, `SecimAlani<TEnum>`…; form her alanın kendi editörünü oluşturur |
| Generic arayüz bileşeni | `KayitModulu<T>` + `ModulTanimi<T>`: 9 tablonun liste/form ekranı tek bir sınıftan, tanımlara göre üretilir |
| Kalıtım (raporlarda) | `TabloRaporu : XtraReport` tek bir şablondur; bakım, hasat ve stok raporları `RaporTanimlari` içinde yalnızca sütun ve gruplama tanımlarıyla üretilir |
| Kayıt türleri (record) | `RaporDonemi`, `HasatKaydi`, `BakimDurumSatiri`, `RaporSutunu`: değişmez veri taşıyıcıları |
| Olaylar (event) | `ModulKontrolu.Bildirim`, `VeriDegisti`, `GitIstegi`: ekranlar birbirini bilmeden ana pencere üzerinden haberleşir |
| Asenkron programlama | `SoruSorAsync`, `GunlukOzetAsync`; `CancellationToken` ile "Durdur"; açılış ekranı veritabanını `Task.Run` ile arka planda hazırlar |

Sınıf, kullanım durumu, etkinlik, sıralama ve etkileşim diyagramları proje raporunun 2.5 bölümündedir.

## Yapay zekâ kullanımı

- **Uygulama özelliği olarak:** Sera Asistanı, Google Gemini API ile çalışır. Asistan, soru sorulduğu andaki kayıtlardan oluşturulan özet üzerinden Türkçe yanıt verir; kayıt ekleyemez, değiştiremez ya da silemez.
- **Geliştirme sürecinde:** Kod yazımı, hata ayıklama, diyagramlar, kurulum betikleri ve raporun düzenlenmesinde yardımcı olarak Claude (Anthropic) kullanılmıştır. Bu kullanım proje raporunun önsözünde ve 6. bölümünde belirtilmiştir.
