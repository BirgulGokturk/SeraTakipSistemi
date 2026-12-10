using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Business.Models;

/// <summary>
/// Gösterge panelinde gösterilen özet sayılar ve listeler.
/// </summary>
public sealed class GostergeOzeti
{
    public int AktifSeraSayisi { get; init; }
    public int AktifEkimSayisi { get; init; }
    public int ToplamFideSayisi { get; init; }
    public int BugunkuBakimSayisi { get; init; }
    public int BugunTamamlananBakimSayisi { get; init; }
    public int GecikenBakimSayisi { get; init; }
    public int KritikStokSayisi { get; init; }
    public decimal BuAyHasatKg { get; init; }
    public int YaklasanHasatSayisi { get; init; }
    public int UyariVerenSeraSayisi { get; init; }

    /// <summary>Geciken ve bugün yapılması gereken bakımlar.</summary>
    public IReadOnlyList<BekleyenIs> BekleyenIsler { get; init; } = [];

    /// <summary>Her aktif seranın son ölçümü ve bitkiler için uygunluğu.</summary>
    public IReadOnlyList<SeraDurumu> SeraDurumlari { get; init; } = [];

    /// <summary>Tahmini hasat tarihi yaklaşan (ya da geçen) ekimler.</summary>
    public IReadOnlyList<YaklasanHasat> YaklasanHasatlar { get; init; } = [];

    /// <summary>Grafik için son günlerin ölçümleri (eskiden yeniye).</summary>
    public IReadOnlyList<OlcumNoktasi> SonOlcumler { get; init; } = [];
}

public sealed class BekleyenIs
{
    [Browsable(false)]
    public int BakimKaydiId { get; init; }

    [Display(Name = "Tarih")]
    public DateTime PlanlananTarih { get; init; }

    [Display(Name = "Bakım")]
    public string BakimTuru { get; init; } = string.Empty;

    [Browsable(false)]
    public string RenkKodu { get; init; } = "#4CAF50";

    [Display(Name = "Bitki")]
    public string Bitki { get; init; } = string.Empty;

    [Display(Name = "Sera")]
    public string Sera { get; init; } = string.Empty;

    [Display(Name = "Sorumlu")]
    public string Personel { get; init; } = string.Empty;

    /// <summary>0 ise bugün yapılacak, pozitifse o kadar gün gecikmiş.</summary>
    [Browsable(false)]
    public int GecikmeGun { get; init; }

    [Display(Name = "Durum")]
    public string DurumMetni => GecikmeGun > 0 ? $"{GecikmeGun} gün gecikti" : "Bugün";
}

public enum OrtamUygunlugu
{
    VeriYok,
    Uygun,
    Uyari
}

public sealed class SeraDurumu
{
    [Browsable(false)]
    public int SeraId { get; init; }

    [Display(Name = "Sera")]
    public string SeraAdi { get; init; } = string.Empty;

    [Display(Name = "Ekili bitkiler")]
    public string Bitkiler { get; init; } = string.Empty;

    [Display(Name = "Son ölçüm")]
    public DateTime? SonOlcumZamani { get; init; }

    [Display(Name = "Sıcaklık (°C)")]
    public decimal? Sicaklik { get; init; }

    [Display(Name = "Nem (%)")]
    public int? Nem { get; init; }

    [Display(Name = "Değerlendirme")]
    public string Degerlendirme { get; init; } = string.Empty;

    [Browsable(false)]
    public OrtamUygunlugu Uygunluk { get; init; }
}

public sealed class YaklasanHasat
{
    [Browsable(false)]
    public int EkimId { get; init; }

    [Display(Name = "Bitki")]
    public string Bitki { get; init; } = string.Empty;

    [Display(Name = "Sera")]
    public string Sera { get; init; } = string.Empty;

    [Display(Name = "Tahmini hasat")]
    public DateTime TahminiHasatTarihi { get; init; }

    [Browsable(false)]
    public int KalanGun { get; init; }

    [Display(Name = "Kalan")]
    public string KalanMetni => KalanGun switch
    {
        < 0 => $"{-KalanGun} gün geçti",
        0 => "Bugün",
        _ => $"{KalanGun} gün"
    };
}

public sealed record OlcumNoktasi(string Sera, DateTime Zaman, decimal Sicaklik, int Nem);
