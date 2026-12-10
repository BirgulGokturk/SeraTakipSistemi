using System.Globalization;
using SeraTakip.Business.Models;
using SeraTakip.Business.Services;

namespace SeraTakip.UI.Yazdirma;

/// <summary>Uygulamadaki yazdırılabilir raporlar: hangi sütunlar, nasıl gruplanır, özette ne yazar.</summary>
internal static class RaporTanimlari
{
    private const string Tarih = "{0:dd.MM.yyyy}";
    private const string Miktar = "{0:#,##0.##}";

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Dönemdeki bakımlar, seralara göre gruplanmış (yatay sayfa).</summary>
    public static TabloRaporu BakimRaporu(RaporServisi servis, RaporDonemi donem)
    {
        var satirlar = servis.BakimRaporu(donem);
        int Sayi(Func<BakimRaporSatiri, bool> kosul) => satirlar.Count(kosul);

        return new TabloRaporu(
            "Bakım raporu",
            "Planlanan, yapılan ve geciken bakımlar",
            donem,
            [
                new(nameof(BakimRaporSatiri.PlanlananTarih), "Plan tarihi", 10, Tarih),
                new(nameof(BakimRaporSatiri.BakimTuru), "Bakım", 12),
                new(nameof(BakimRaporSatiri.Bitki), "Bitki", 11),
                new(nameof(BakimRaporSatiri.Sorumlu), "Sorumlu", 14),
                new(nameof(BakimRaporSatiri.Durum), "Durum", 13, RenkIfadesi:
                    "Iif(Contains([Durum], 'gecikti'), 'Firebrick', Iif([Durum] == 'Yapıldı', 'ForestGreen', Iif([Durum] == 'İptal', 'Gray', 'Black')))"),
                new(nameof(BakimRaporSatiri.YapilmaTarihi), "Yapıldı", 10, Tarih),
                new(nameof(BakimRaporSatiri.Malzeme), "Kullanılan malzeme", 24)
            ],
            satirlar,
            [
                ("Toplam bakım", Sayi(_ => true).ToString(Turkce)),
                ("Yapılan", Sayi(s => s.Durum == "Yapıldı").ToString(Turkce)),
                ("Geciken", Sayi(s => s.Durum.EndsWith("gecikti")).ToString(Turkce)),
                ("Bekleyen", Sayi(s => s.Durum == "Planlandı").ToString(Turkce)),
                ("İptal", Sayi(s => s.Durum == "İptal").ToString(Turkce))
            ],
            yatay: true,
            grupAlani: nameof(BakimRaporSatiri.Sera));
    }

    /// <summary>Dönemdeki hasatlar, bitkilere göre gruplanmış; ara ve genel toplamlarla.</summary>
    public static TabloRaporu HasatRaporu(RaporServisi servis, RaporDonemi donem)
    {
        var satirlar = servis.HasatRaporu(donem);
        decimal toplam = satirlar.Sum(s => s.MiktarKg);

        return new TabloRaporu(
            "Hasat raporu",
            "Bitkilere göre hasat edilen ürün miktarları",
            donem,
            [
                new(nameof(HasatRaporSatiri.HasatTarihi), "Tarih", 13, Tarih),
                new(nameof(HasatRaporSatiri.Sera), "Sera", 24),
                new(nameof(HasatRaporSatiri.Kalite), "Kalite", 13),
                new(nameof(HasatRaporSatiri.MiktarKg), "Miktar (kg)", 14, Miktar, SagaYasli: true, Toplanir: true),
                new(nameof(HasatRaporSatiri.Notlar), "Not", 36)
            ],
            satirlar,
            [
                ("Toplam hasat", $"{toplam.ToString("#,##0.##", Turkce)} kg"),
                ("Hasat sayısı", satirlar.Count.ToString(Turkce)),
                ("Bitki çeşidi", satirlar.Select(s => s.Bitki).Distinct().Count().ToString(Turkce))
            ],
            grupAlani: nameof(HasatRaporSatiri.Bitki));
    }

    /// <summary>Malzemelerin güncel stok durumu, türlere göre gruplanmış.</summary>
    public static TabloRaporu StokRaporu(RaporServisi servis)
    {
        var satirlar = servis.StokRaporu();

        return new TabloRaporu(
            "Stok durumu raporu",
            $"Malzemelerin {DateTime.Today.ToString("d MMMM yyyy", Turkce)} itibarıyla stok durumu",
            null,
            [
                new(nameof(StokRaporSatiri.Malzeme), "Malzeme", 34),
                new(nameof(StokRaporSatiri.Stok), "Stok", 14, Miktar, SagaYasli: true),
                new(nameof(StokRaporSatiri.Birim), "Birim", 10),
                new(nameof(StokRaporSatiri.KritikSeviye), "Kritik seviye", 16, Miktar, SagaYasli: true),
                new(nameof(StokRaporSatiri.Durum), "Durum", 14, RenkIfadesi:
                    "Iif([Durum] == 'Kritik', 'Firebrick', 'ForestGreen')")
            ],
            satirlar,
            [
                ("Malzeme sayısı", satirlar.Count.ToString(Turkce)),
                ("Kritik seviyede", satirlar.Count(s => s.Durum == "Kritik").ToString(Turkce))
            ],
            grupAlani: nameof(StokRaporSatiri.Tur));
    }
}
