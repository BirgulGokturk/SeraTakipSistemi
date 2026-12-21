using DevExpress.XtraEditors;
using SeraTakip.Business.Services;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Moduller.Alanlar;
using SeraTakip.UI.Tema;

namespace SeraTakip.UI.Moduller;

/// <summary>
/// Menüdeki ekranların tanımları: her tablo için hangi sütunların, hangi form alanlarının,
/// hangi hızlı filtrelerin gösterileceği burada tek yerde toplanmıştır.
/// </summary>
internal static class ModulTanimlari
{
    public static ModulKontrolu Olustur(ModulAnahtari anahtar) => anahtar switch
    {
        ModulAnahtari.GostergePaneli => new GostergePaneli(),
        ModulAnahtari.Raporlar => new Raporlar(),
        ModulAnahtari.SeraAsistani => new SeraAsistani(),
        ModulAnahtari.Seralar => new KayitModulu<Sera>(Seralar()),
        ModulAnahtari.Ekimler => new KayitModulu<Ekim>(Ekimler()),
        ModulAnahtari.Hasatlar => new KayitModulu<Hasat>(Hasatlar()),
        ModulAnahtari.BakimPlani => new KayitModulu<BakimKaydi>(BakimPlani()),
        ModulAnahtari.BakimTakvimi => new BakimTakvimi(),
        ModulAnahtari.OrtamOlcumleri => new KayitModulu<OrtamOlcumu>(OrtamOlcumleri()),
        ModulAnahtari.BitkiTurleri => new KayitModulu<BitkiTuru>(BitkiTurleri()),
        ModulAnahtari.BakimTurleri => new KayitModulu<BakimTuru>(BakimTurleri()),
        ModulAnahtari.Personel => new KayitModulu<Personel>(PersonelTanimi()),
        ModulAnahtari.Malzemeler => new KayitModulu<Malzeme>(Malzemeler()),
        _ => throw new ArgumentOutOfRangeException(nameof(anahtar))
    };

    // ------------------------------------------------------------------ Üretim

    private static ModulTanimi<Sera> Seralar() => new()
    {
        Baslik = "Seralar",
        Aciklama = "Üretim yaptığınız seraları tanımlayın; alanını, tipini ve kullanım durumunu takip edin.",
        Ikon = Ikonlar.Sera,
        TekilAd = "sera",
        ServisOlustur = () => new KayitServisi<Sera>(),
        Kolonlar =
        [
            new("Ad", "Sera adı"),
            new("Tip"),
            new("Konum"),
            new("AlanM2", Genislik: 110),
            KolonTanimi.Rozet("Kullanım")
        ],
        Alanlar =
        [
            new MetinAlani("Ad", "Sera adı", "Genel bilgiler", 100) { Zorunlu = true, Ornek = "ör. A Blok Serası" },
            new SecimAlani<SeraTipi>("Tip", "Sera tipi", "Genel bilgiler"),
            new MetinAlani("Konum", "Konum", "Genel bilgiler", 200) { Ornek = "ör. Kuzey parsel" },
            new SayiAlani("AlanM2", "Alan (m²)", "Ölçü ve kullanım", 0, Sera.MaksimumAlanM2, 2) { Zorunlu = true },
            new OnayAlani("Aktif", "Kullanım durumu", "Ölçü ve kullanım", "Kullanımda", "Kullanım dışı") { YaninaEkle = true }
        ],
        Filtreler =
        [
            new("Tümü", _ => true),
            new("Kullanımda", s => s.Aktif),
            new("Kullanım dışı", s => !s.Aktif)
        ],
        Rozet = s => s.Aktif ? new("Kullanımda", Durum.Basarili) : new("Kullanım dışı", Durum.Pasif),
        SilmeUyarisi = "Seraya ait ortam ölçümleri de silinir. Ekimi olan bir sera silinemez.",
        Siralama = ("Ad", false)
    };

    private static ModulTanimi<Ekim> Ekimler() => new()
    {
        Baslik = "Ekimler",
        Aciklama = "Hangi seraya ne zaman, hangi bitkiden kaç fide ekildiğini ve ekimlerin durumunu izleyin.",
        Ikon = Ikonlar.Fide,
        TekilAd = "ekim",
        ServisOlustur = () => new EkimServisi(),
        Kolonlar =
        [
            new("BitkiTuru", "Bitki"),
            new("Sera"),
            new("EkimTarihi", Genislik: 100),
            new("FideSayisi", Genislik: 90),
            new("GecenGun", Genislik: 85),
            new("TahminiHasatTarihi", Genislik: 110),
            KolonTanimi.Rozet()
        ],
        Alanlar =
        [
            new IliskiAlani("SeraId", "Sera", "Ekim bilgileri", SeraSecenekleri) { Zorunlu = true },
            new IliskiAlani("BitkiTuruId", "Bitki türü", "Ekim bilgileri", BitkiSecenekleri) { Zorunlu = true },
            new TarihAlani("EkimTarihi", "Ekim tarihi", "Ekim bilgileri") { Zorunlu = true },
            new SayiAlani("FideSayisi", "Fide sayısı", "Ekim bilgileri", 0, 1_000_000) { Zorunlu = true, YaninaEkle = true },
            new SecimAlani<EkimDurumu>("Durum", "Durum", "Takip"),
            new TarihAlani("TahminiHasatTarihi", "Tahmini hasat", "Takip")
            {
                BosOlabilir = true,
                YaninaEkle = true,
                Ipucu = "Bitki türü ve ekim tarihine göre kendiliğinden hesaplanır."
            },
            new NotAlani("Notlar", "Notlar", "Takip", 500) { Ornek = "Ekimle ilgili notlar...", KutuYuksekligi = 52 }
        ],
        Filtreler =
        [
            new("Devam eden", e => e.Durum is EkimDurumu.Ekildi or EkimDurumu.Buyuyor or EkimDurumu.HasatDonemi),
            new("Hasat döneminde", e => e.Durum == EkimDurumu.HasatDonemi),
            new("Tamamlanan", e => e.Durum is EkimDurumu.Tamamlandi or EkimDurumu.Iptal),
            new("Tümü", _ => true)
        ],
        Rozet = e => new(EnumMetni.Al(e.Durum), e.Durum switch
        {
            EkimDurumu.Ekildi => Durum.Bilgi,
            EkimDurumu.Buyuyor => Durum.Basarili,
            EkimDurumu.HasatDonemi => Durum.Uyari,
            _ => Durum.Pasif
        }),
        AlanDegistiginde = (ekim, alan) =>
        {
            if (alan is not (nameof(Ekim.BitkiTuruId) or nameof(Ekim.EkimTarihi)))
                return false;
            new EkimServisi().TahminiHasatTarihiniHesapla(ekim);
            return true;
        },
        SilmeUyarisi = "Bu ekime ait bakım ve hasat kayıtları da silinir.",
        Siralama = ("EkimTarihi", true)
    };

    private static ModulTanimi<Hasat> Hasatlar() => new()
    {
        Baslik = "Hasatlar",
        Aciklama = "Ekimlerden alınan ürünleri miktar ve kalite sınıfıyla kaydedin.",
        Ikon = Ikonlar.Hasat,
        TekilAd = "hasat",
        ServisOlustur = () => new HasatServisi(),
        Kolonlar =
        [
            new("HasatTarihi", Genislik: 100),
            new("Ekim.BitkiTuru.Ad", "Bitki"),
            new("Ekim.Sera.Ad", "Sera"),
            new("MiktarKg", Genislik: 100),
            KolonTanimi.Rozet("Kalite", 110),
            new("Notlar")
        ],
        Alanlar =
        [
            new IliskiAlani("EkimId", "Ekim", "Hasat bilgileri", EkimSecenekleri) { Zorunlu = true },
            new TarihAlani("HasatTarihi", "Hasat tarihi", "Hasat bilgileri") { Zorunlu = true },
            new SayiAlani("MiktarKg", "Miktar (kg)", "Hasat bilgileri", 0, 1_000_000, 2) { Zorunlu = true, YaninaEkle = true },
            new SecimAlani<KaliteSinifi>("Kalite", "Kalite sınıfı", "Hasat bilgileri"),
            new NotAlani("Notlar", "Notlar", "Notlar", 500) { Ornek = "Hasatla ilgili notlar..." }
        ],
        Filtreler =
        [
            new("Tümü", _ => true),
            new("Bu ay", h => h.HasatTarihi >= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)),
            new("Son 30 gün", h => h.HasatTarihi >= DateTime.Today.AddDays(-30))
        ],
        Rozet = h => new(EnumMetni.Al(h.Kalite), h.Kalite switch
        {
            KaliteSinifi.Ekstra => Durum.Basarili,
            KaliteSinifi.Birinci => Durum.Bilgi,
            _ => Durum.Uyari
        }),
        KayitMetni = h => $"{h.HasatTarihi:dd.MM.yyyy} tarihli {h.MiktarKg:#,##0.##} kg hasat",
        Toplam = ("MiktarKg", "Toplam: {0:#,##0.##} kg"),
        Siralama = ("HasatTarihi", true)
    };

    // ------------------------------------------------------------------ Bakım ve ortam

    private static ModulTanimi<BakimKaydi> BakimPlani() => new()
    {
        Baslik = "Bakım planı",
        Aciklama = "Sulama, gübreleme, ilaçlama gibi işleri planlayın; yapılanları işaretleyin, gecikenleri görün.",
        Ikon = Ikonlar.BakimPlani,
        TekilAd = "bakım kaydı",
        ServisOlustur = () => new BakimKaydiServisi(),
        Kolonlar =
        [
            new("PlanlananTarih", "Plan tarihi", 100),
            new("BakimTuru", "Bakım"),
            new("Ekim.BitkiTuru.Ad", "Bitki"),
            new("Ekim.Sera.Ad", "Sera"),
            new("Personel", "Sorumlu"),
            new("YapilmaTarihi", "Yapıldı", 100),
            KolonTanimi.Rozet(genislik: 140)
        ],
        RenkNoktasi = ("BakimTuru", b => b.BakimTuru?.RenkKodu),
        Alanlar =
        [
            new IliskiAlani("EkimId", "Ekim", "Bakım bilgileri", EkimSecenekleri) { Zorunlu = true },
            new IliskiAlani("BakimTuruId", "Bakım türü", "Bakım bilgileri", BakimTuruSecenekleri) { Zorunlu = true },
            new TarihAlani("PlanlananTarih", "Planlanan tarih", "Bakım bilgileri") { Zorunlu = true },
            new IliskiAlani("PersonelId", "Sorumlu", "Bakım bilgileri", PersonelSecenekleri) { BosOlabilir = true, YaninaEkle = true },
            new SecimAlani<BakimDurumu>("Durum", "Durum", "Uygulama"),
            new TarihAlani("YapilmaTarihi", "Yapıldığı tarih", "Uygulama") { BosOlabilir = true, YaninaEkle = true },
            new IliskiAlani("MalzemeId", "Kullanılan malzeme", "Uygulama", MalzemeSecenekleri) { BosOlabilir = true },
            new SayiAlani("KullanilanMiktar", "Miktar", "Uygulama", 0, 100_000, 2) { BosOlabilir = true, YaninaEkle = true },
            // Ayrı grup yerine "Uygulama" içinde, alçak bir kutu: form dizüstü ekranlarda da kaydırmadan sığsın.
            new NotAlani("Aciklama", "Açıklama", "Uygulama", 500) { Ornek = "Yapılan işle ilgili notlar...", KutuYuksekligi = 52 }
        ],
        Filtreler =
        [
            new("Bekleyen", b => b.Durum == BakimDurumu.Planlandi),
            new("Bugün", b => b.Durum == BakimDurumu.Planlandi && b.PlanlananTarih.Date == DateTime.Today),
            new("Geciken", b => b.GecikmisMi),
            new("Bu hafta", b => b.Durum == BakimDurumu.Planlandi && b.PlanlananTarih.Date >= DateTime.Today && b.PlanlananTarih.Date < DateTime.Today.AddDays(7)),
            new("Yapılan", b => b.Durum == BakimDurumu.Yapildi),
            new("Tümü", _ => true)
        ],
        Rozet = b => b switch
        {
            { GecikmisMi: true } => new($"{(DateTime.Today - b.PlanlananTarih.Date).Days} gün gecikti", Durum.Kritik),
            { Durum: BakimDurumu.Planlandi } when b.PlanlananTarih.Date == DateTime.Today => new("Bugün", Durum.Uyari),
            { Durum: BakimDurumu.Planlandi } => new("Planlandı", Durum.Bilgi),
            { Durum: BakimDurumu.Yapildi } => new("Yapıldı", Durum.Basarili),
            _ => new("İptal", Durum.Pasif)
        },
        EkIslemler =
        [
            new("Yapıldı olarak işaretle", Ikonlar.Tamamla, b => b.Durum == BakimDurumu.Planlandi, (b, _) =>
            {
                string? stokNotu = new BakimKaydiServisi().Tamamla(b.Id);
                return stokNotu is null ? "Bakım yapıldı olarak işaretlendi." : $"Bakım yapıldı olarak işaretlendi. {stokNotu}";
            })
        ],
        AlanDegistiginde = (bakim, alan) =>
        {
            if (alan != nameof(BakimKaydi.Durum))
                return false;

            // "Yapıldı" seçilince tarih bugün olarak önerilir; başka duruma dönülünce tarih temizlenir.
            if (bakim.Durum == BakimDurumu.Yapildi && bakim.YapilmaTarihi is null)
                bakim.YapilmaTarihi = DateTime.Today;
            else if (bakim.Durum != BakimDurumu.Yapildi && bakim.YapilmaTarihi is not null)
                bakim.YapilmaTarihi = null;
            else
                return false;
            return true;
        },
        Siralama = ("PlanlananTarih", false)
    };

    private static ModulTanimi<OrtamOlcumu> OrtamOlcumleri() => new()
    {
        Baslik = "Ortam ölçümleri",
        Aciklama = "Seralardaki sıcaklık ve nem ölçümlerini kaydedin; geçmiş değerleri inceleyin.",
        Ikon = Ikonlar.OrtamOlcumu,
        TekilAd = "ölçüm",
        ServisOlustur = () => new OrtamOlcumuServisi(),
        Kolonlar =
        [
            new("OlcumZamani", Genislik: 140),
            new("Sera"),
            new("Sicaklik"),
            new("Nem"),
            new("ToprakNemi")
        ],
        Alanlar =
        [
            new IliskiAlani("SeraId", "Sera", "Ölçüm", SeraSecenekleri) { Zorunlu = true },
            new TarihAlani("OlcumZamani", "Ölçüm zamanı", "Ölçüm", saatli: true) { Zorunlu = true },
            new SayiAlani("Sicaklik", "Sıcaklık (°C)", "Değerler", -30, 60, 1) { Zorunlu = true },
            new SayiAlani("Nem", "Hava nemi (%)", "Değerler", 0, 100) { Zorunlu = true, YaninaEkle = true },
            new SayiAlani("ToprakNemi", "Toprak nemi (%)", "Değerler", 0, 100)
            {
                BosOlabilir = true,
                Ipucu = "Ölçülmediyse boş bırakılabilir."
            }
        ],
        Filtreler =
        [
            new("Son 7 gün", o => o.OlcumZamani >= DateTime.Today.AddDays(-6)),
            new("Son 24 saat", o => o.OlcumZamani >= DateTime.Now.AddHours(-24)),
            new("Tümü", _ => true)
        ],
        KayitMetni = o => $"{o.OlcumZamani:dd.MM.yyyy HH:mm} tarihli ölçüm",
        Siralama = ("OlcumZamani", true)
    };

    // ------------------------------------------------------------------ Tanımlar

    private static ModulTanimi<BitkiTuru> BitkiTurleri() => new()
    {
        Baslik = "Bitki türleri",
        Aciklama = "Yetiştirdiğiniz bitkilerin ideal sıcaklık ve nem aralıklarını, sulama ve hasat sürelerini tanımlayın.",
        Ikon = Ikonlar.Yaprak,
        TekilAd = "bitki türü",
        ServisOlustur = () => new KayitServisi<BitkiTuru>(),
        Kolonlar =
        [
            new("Ad", "Bitki"),
            new("Kategori"),
            new("MinSicaklik", "En düşük °C"),
            new("MaxSicaklik", "En yüksek °C"),
            new("MinNem", "En düşük nem %"),
            new("MaxNem", "En yüksek nem %"),
            new("SulamaAraligiGun", "Sulama (gün)"),
            new("HasatSuresiGun", "Hasat (gün)")
        ],
        Alanlar =
        [
            new MetinAlani("Ad", "Bitki adı", "Genel bilgiler", 100) { Zorunlu = true, Ornek = "ör. Domates" },
            new SecimAlani<BitkiKategorisi>("Kategori", "Kategori", "Genel bilgiler") { YaninaEkle = true },
            new SayiAlani("MinSicaklik", "En düşük sıcaklık (°C)", "İdeal koşullar", -20, 50, 1),
            new SayiAlani("MaxSicaklik", "En yüksek sıcaklık (°C)", "İdeal koşullar", -20, 50, 1) { YaninaEkle = true },
            new SayiAlani("MinNem", "En düşük hava nemi (%)", "İdeal koşullar", 0, 100),
            new SayiAlani("MaxNem", "En yüksek hava nemi (%)", "İdeal koşullar", 0, 100) { YaninaEkle = true },
            new SayiAlani("SulamaAraligiGun", "Sulama aralığı (gün)", "Bakım ve hasat", 1, 60) { Zorunlu = true },
            new SayiAlani("HasatSuresiGun", "Hasat süresi (gün)", "Bakım ve hasat", 1, 730)
            {
                Zorunlu = true,
                YaninaEkle = true,
                Ipucu = "Ekimlerin tahmini hasat tarihi buna göre hesaplanır."
            }
        ],
        Filtreler =
        [
            new("Tümü", _ => true),
            .. Enum.GetValues<BitkiKategorisi>().Select(k => new HizliFiltre<BitkiTuru>(EnumMetni.Al(k), b => b.Kategori == k))
        ],
        SilmeUyarisi = "Bu türden ekim yapılmışsa silinemez.",
        Siralama = ("Ad", false)
    };

    private static ModulTanimi<BakimTuru> BakimTurleri() => new()
    {
        Baslik = "Bakım türleri",
        Aciklama = "Sulama, gübreleme, ilaçlama gibi bakım işlerini ve takvimdeki renklerini tanımlayın.",
        Ikon = Ikonlar.BakimTuru,
        TekilAd = "bakım türü",
        ServisOlustur = () => new KayitServisi<BakimTuru>(),
        Kolonlar =
        [
            new("Ad", "Bakım türü"),
            new("VarsayilanTekrarGun", "Tekrar (gün)", 110),
            new("Aciklama")
        ],
        RenkNoktasi = ("Ad", t => t.RenkKodu),
        Alanlar =
        [
            new MetinAlani("Ad", "Bakım türü adı", "Genel bilgiler", 100) { Zorunlu = true, Ornek = "ör. Sulama" },
            new SayiAlani("VarsayilanTekrarGun", "Tekrar (gün)", "Genel bilgiler", 0, 365)
            {
                Ipucu = "0 girilirse bakım düzenli tekrarlanmaz."
            },
            new RenkAlani("RenkKodu", "Takvim rengi", "Genel bilgiler") { YaninaEkle = true },
            new NotAlani("Aciklama", "Açıklama", "Açıklama", 300) { Ornek = "Bu bakımın nasıl yapılacağı..." }
        ],
        SilmeUyarisi = "Bu türde bakım kaydı varsa silinemez.",
        Siralama = ("Ad", false)
    };

    private static ModulTanimi<Personel> PersonelTanimi() => new()
    {
        Baslik = "Personel",
        Aciklama = "Bakım işlerinden sorumlu çalışanları ve iletişim bilgilerini yönetin.",
        Ikon = Ikonlar.Personel,
        TekilAd = "personel",
        ServisOlustur = () => new KayitServisi<Personel>(),
        Kolonlar =
        [
            new("AdSoyad"),
            new("Gorev"),
            new("Telefon"),
            KolonTanimi.Rozet()
        ],
        Alanlar =
        [
            new MetinAlani("AdSoyad", "Ad soyad", "Kişisel bilgiler", 100) { Zorunlu = true, Ornek = "ör. Ayşe Yılmaz" },
            new MetinAlani("Gorev", "Görev", "Kişisel bilgiler", 50) { Ornek = "ör. Sera sorumlusu" },
            new MetinAlani("Telefon", "Telefon", "İletişim ve durum", 20) { Ornek = "0555 123 45 67" },
            new OnayAlani("Aktif", "Çalışma durumu", "İletişim ve durum", "Çalışıyor", "Ayrıldı") { YaninaEkle = true }
        ],
        Filtreler =
        [
            new("Çalışan", p => p.Aktif),
            new("Ayrılan", p => !p.Aktif),
            new("Tümü", _ => true)
        ],
        Rozet = p => p.Aktif ? new("Çalışıyor", Durum.Basarili) : new("Ayrıldı", Durum.Pasif),
        KayitMetni = p => p.AdSoyad,
        SilmeUyarisi = "Bakım kayıtlarındaki sorumlu bilgisi boşaltılır.",
        Siralama = ("AdSoyad", false)
    };

    private static ModulTanimi<Malzeme> Malzemeler() => new()
    {
        Baslik = "Malzemeler",
        Aciklama = "Gübre, ilaç, tohum gibi malzemelerin stoklarını izleyin; kritik seviyeye inenleri görün.",
        Ikon = Ikonlar.Malzeme,
        TekilAd = "malzeme",
        ServisOlustur = () => new MalzemeServisi(),
        Kolonlar =
        [
            new("Ad", "Malzeme"),
            new("Tur"),
            new("StokMiktari", "Stok", 90),
            new("Birim", Genislik: 70),
            new("KritikStokSeviyesi", "Kritik seviye", 100),
            KolonTanimi.Rozet("Stok durumu")
        ],
        Alanlar =
        [
            new MetinAlani("Ad", "Malzeme adı", "Genel bilgiler", 100) { Zorunlu = true, Ornek = "ör. Solucan gübresi" },
            new SecimAlani<MalzemeTuru>("Tur", "Tür", "Genel bilgiler"),
            new MetinAlani("Birim", "Birim", "Genel bilgiler", 20) { Zorunlu = true, Ornek = "kg, lt, adet", YaninaEkle = true },
            new SayiAlani("StokMiktari", "Stok miktarı", "Stok", 0, 1_000_000, 2),
            new SayiAlani("KritikStokSeviyesi", "Kritik seviye", "Stok", 0, 1_000_000, 2)
            {
                YaninaEkle = true,
                Ipucu = "Stok bu seviyeye inince kritik sayılır."
            }
        ],
        Filtreler =
        [
            new("Tümü", _ => true),
            new("Kritik stok", m => m.StokKritikMi)
        ],
        Rozet = m => m.StokKritikMi ? new("Kritik", Durum.Kritik) : new("Yeterli", Durum.Basarili),
        EkIslemler =
        [
            new("Stok ekle", Ikonlar.Ekle, _ => true, (malzeme, sahip) =>
            {
                decimal? girilen = XtraInputBox.Show(sahip, $"{malzeme.Ad} için eklenecek miktar ({malzeme.Birim}):", "Stok ekle", 0m);
                if (girilen is not decimal miktar || miktar <= 0)
                    return null;
                new MalzemeServisi().StokEkle(malzeme.Id, miktar);
                return $"{malzeme.Ad} stoğuna {miktar:#,##0.##} {malzeme.Birim} eklendi.";
            })
        ],
        SilmeUyarisi = "Bakım kayıtlarındaki malzeme bilgisi boşaltılır.",
        Siralama = ("Ad", false)
    };

    // ------------------------------------------------------------------ Açılır liste kaynakları

    private static IEnumerable<SecimOgesi> SeraSecenekleri() =>
        new KayitServisi<Sera>().Listele()
            .OrderByDescending(s => s.Aktif).ThenBy(s => s.Ad)
            .Select(s => new SecimOgesi(s.Id, s.Aktif ? s.Ad : $"{s.Ad} (kullanım dışı)"));

    private static IEnumerable<SecimOgesi> BitkiSecenekleri() =>
        new KayitServisi<BitkiTuru>().Listele()
            .OrderBy(b => b.Ad)
            .Select(b => new SecimOgesi(b.Id, $"{b.Ad} · {EnumMetni.Al(b.Kategori)}"));

    private static IEnumerable<SecimOgesi> EkimSecenekleri() =>
        new EkimServisi().Listele()
            .OrderBy(e => e.Durum is EkimDurumu.Tamamlandi or EkimDurumu.Iptal)
            .ThenByDescending(e => e.EkimTarihi)
            .Select(e => new SecimOgesi(e.Id, e.Durum is EkimDurumu.Tamamlandi or EkimDurumu.Iptal
                ? $"{e} – {EnumMetni.Al(e.Durum).ToLower()}"
                : e.ToString()));

    private static IEnumerable<SecimOgesi> BakimTuruSecenekleri() =>
        new KayitServisi<BakimTuru>().Listele()
            .OrderBy(t => t.Ad)
            .Select(t => new SecimOgesi(t.Id, t.Ad));

    private static IEnumerable<SecimOgesi> PersonelSecenekleri() =>
        new KayitServisi<Personel>().Listele()
            .OrderByDescending(p => p.Aktif).ThenBy(p => p.AdSoyad)
            .Select(p => new SecimOgesi(p.Id, string.IsNullOrWhiteSpace(p.Gorev) ? p.AdSoyad : $"{p.AdSoyad} · {p.Gorev}"));

    private static IEnumerable<SecimOgesi> MalzemeSecenekleri() =>
        new KayitServisi<Malzeme>().Listele()
            .OrderBy(m => m.Ad)
            .Select(m => new SecimOgesi(m.Id, $"{m.Ad} ({m.StokMiktari:#,##0.##} {m.Birim} stokta)"));
}
