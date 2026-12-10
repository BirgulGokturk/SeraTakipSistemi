# 🌱 Sera Ekim ve Bakım Takip Sistemi

Nesne Tabanlı Programlama dersi dönem projesi.
Seraların, ekimlerin, bakım işlemlerinin (sulama, gübreleme, ilaçlama, budama), ortam ölçümlerinin ve hasatların takibi için geliştirilen Windows masaüstü uygulaması.

**Hazırlayan:** _Ad Soyad – Öğrenci No_

## Özellikler ve durum

- [x] Katmanlı mimari (Entities, DataAccess, Business, UI)
- [x] SQLite veritabanı, EF Core migration ve örnek veriler
- [x] Sera temasına uygun yeşil arayüz: sol menü, ekran başlıkları, kartlara ayrılmış alanlar, durum çubuğu
- [x] Gösterge paneli: özet kutucukları, bugünün işleri (tek tıkla "Yapıldı"), sıcaklık/nem grafiği (ChartControl), sera durumu ve yaklaşan hasatlar
- [x] 9 tablo için liste + form ekranları: ekle / güncelle / sil, gruplu ve zorunlu alanları işaretli formlar, hızlı filtreler, arama
- [x] Kaydedilmemiş değişiklik uyarısı, form içinde hata mesajları, klavye kısayolları (Ctrl+N, Ctrl+S, Esc, Delete, F5)
- [x] Gecikmiş bakımların, kritik stokların ve uygun olmayan ortam koşullarının renkli etiketlerle vurgulanması
- [x] Excel'e aktarma ve yazdırma önizlemesi
- [x] Bakım takvimi (SchedulerControl): aylık / haftalık / liste görünümü, sürükle-bırak ile tarih değiştirme, takvimden bakım planlama ve "yapıldı" işaretleme
- [x] Raporlar ve analiz: dönem seçimi, hasat ve bakım durumu grafikleri, özet göstergeler
- [x] Yazdırılabilir raporlar (XtraReports): bakım, hasat ve stok raporu; önizleme, yazdırma, PDF olarak kaydetme
- [ ] Yapay zeka destekli "Sera Asistanı"

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil / platform | C#, .NET 10, Windows Forms |
| Geliştirme ortamı | Visual Studio 2026 |
| Arayüz bileşenleri | DevExpress WinForms 26.1 |
| Veritabanı | SQLite |
| Veri erişimi | Entity Framework Core 10 (Code First + migration) |
| Sürüm kontrolü | Git, GitHub |

## Gereksinimler

- Windows 10 veya 11
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü)
- .NET 10 SDK
- DevExpress 26.1 WinForms (deneme veya lisanslı). DevExpress paketleri, kurulumla gelen yerel NuGet kaynağından (`DevExpress 26.1 Local`) yüklenir.

## Çalıştırma

1. Repoyu klonlayın.
2. `SeraTakip.slnx` dosyasını Visual Studio 2026 ile açın.
3. Başlangıç projesi olarak **SeraTakip.UI**'yi seçip **F5** ile çalıştırın.

Uygulama ilk açılışta veritabanını kendisi oluşturur ve örnek verileri ekler.
Veritabanı dosyası `%LOCALAPPDATA%\SeraTakip\seratakip.db` konumundadır; sıfırlamak için uygulama kapalıyken bu klasörü silmeniz yeterlidir.

## Proje yapısı

```
SeraTakip.slnx
└── src/
    ├── SeraTakip.Entities     Tablo sınıfları, enum'lar ve doğrulama kuralları
    ├── SeraTakip.DataAccess   DbContext, tablo ayarları, migration'lar, örnek veriler, generic repository
    ├── SeraTakip.Business     Servisler (iş kuralları) ve özel hata sınıfları
    └── SeraTakip.UI           DevExpress WinForms arayüzü
        ├── Tema               Yeşil renk paleti, ikonlar, Türkçe DevExpress metinleri
        ├── Kontroller         Kart, özet kutucuğu, tablo ve düğme yardımcıları
        ├── Moduller           Gösterge paneli, bakım takvimi, raporlar ve tanımdan üretilen liste + form ekranları
        └── Yazdirma           Ortak rapor şablonu (XtraReport) ve rapor tanımları
```

Bağımlılık yönü: **UI → Business → DataAccess → Entities**. Arayüz veritabanına doğrudan erişmez.

## Veritabanı

9 tablo: `Seralar`, `BitkiTurleri`, `Ekimler`, `BakimTurleri`, `BakimKayitlari`, `Personeller`, `Malzemeler`, `OrtamOlcumleri`, `Hasatlar`.

Tablolar, ilişkiler ve silme kuralları için ER şeması: [docs/veritabani-tasarimi.md](docs/veritabani-tasarimi.md)

Model değiştiğinde yeni migration eklemek için (repo klasöründe):

```powershell
dotnet tool restore
dotnet dotnet-ef migrations add <MigrationAdi> --project src/SeraTakip.DataAccess --startup-project src/SeraTakip.DataAccess --output-dir Migrations
```

Migration'lar uygulama açılırken otomatik uygulanır.

## OOP kavramları nerede kullanıldı?

| Kavram | Projedeki karşılığı |
|---|---|
| Kalıtım | `BaseEntity` → `AdliEntity` → `Sera`, `BitkiTuru`, `BakimTuru`, `Malzeme` |
| Soyut sınıf, şablon metot | `BaseEntity.Dogrula()` akışı sabittir; kurallar alt sınıflardaki `DogrulamaKurallariniUygula()` içinde yazılır |
| Çok biçimlilik | Her tablo sınıfı `DogrulamaKurallariniUygula()`'yı, her servis `Iliskiler`'i kendine göre ezer (override) |
| Arayüz | `IDogrulanabilir`, `IRepository<T>` |
| Generic yapılar | `IRepository<T>`, `EfRepository<T>`, `KayitServisi<T>` |
| Kapsülleme | `Ad`/`AdSoyad` boşlukları kırparak saklanır; `Malzeme.StokDus()` stoğun eksiye düşmesini, `BakimKaydi.Tamamla()` iptal edilmiş bakımın tamamlanmasını engeller |
| İstisna yönetimi | `GecersizVeriException`, `IsKuraliException`; arayüzde `try/catch` ve genel hata yakalayıcı |
| Koleksiyonlar ve LINQ | `ICollection<Ekim>`, `List<T>`, LINQ sorguları |
| Soyut sınıf (arayüzde) | `ModulKontrolu` her ekranın ortak başlığını ve olaylarını sağlar; `Yenile()` her ekranda ayrı yazılır |
| Çok biçimlilik (arayüzde) | `AlanTanimi` → `MetinAlani`, `SayiAlani`, `TarihAlani`, `IliskiAlani`, `SecimAlani<TEnum>`…; form her alanın kendi editörünü oluşturur |
| Generic arayüz bileşeni | `KayitModulu<T>` + `ModulTanimi<T>`: 9 tablonun liste/form ekranı tek bir sınıftan, tanımlara göre üretilir |
| Kalıtım (raporlarda) | `TabloRaporu : XtraReport` tek bir şablondur; bakım, hasat ve stok raporları `RaporTanimlari` içinde yalnızca sütun ve gruplama tanımlarıyla üretilir |
| Kayıt türleri (record) | `RaporDonemi`, `HasatKaydi`, `BakimDurumSatiri`, `RaporSutunu`: değişmez veri taşıyıcıları |
| Olaylar (event) | `ModulKontrolu.Bildirim`, `VeriDegisti`, `GitIstegi`: ekranlar birbirini bilmeden ana pencere üzerinden haberleşir |

## Yapay zeka kullanımı

Geliştirme sürecinde kod yardımı için Claude (Anthropic) kullanılmıştır. Bu durum yazılı raporda da belirtilecektir.
Uygulamaya eklenecek yapay zeka özelliği (Sera Asistanı) proje ilerledikçe bu bölümde açıklanacaktır.
