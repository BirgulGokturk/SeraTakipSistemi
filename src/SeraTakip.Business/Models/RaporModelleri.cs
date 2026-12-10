using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Business.Models;

/// <summary>Raporların kapsadığı tarih aralığı (iki uç da dahil).</summary>
public sealed record RaporDonemi(DateTime Baslangic, DateTime Bitis)
{
    public DateTime Baslangic { get; } = Baslangic.Date;

    public DateTime Bitis { get; } = Bitis.Date;

    /// <summary>Sorgularda kullanılan, dönemden sonraki ilk gün.</summary>
    public DateTime BitisSonrasi => Bitis.AddDays(1);

    public bool IcerirMi(DateTime tarih) => tarih >= Baslangic && tarih < BitisSonrasi;
}

/// <summary>Raporlar ekranındaki grafik ve özet sayılar için hazırlanan veriler.</summary>
public sealed class AnalizOzeti
{
    public required RaporDonemi Donem { get; init; }

    public decimal ToplamHasatKg { get; init; }
    public int HasatSayisi { get; init; }

    /// <summary>Dönemde en çok hasat edilen bitki (hasat yoksa null).</summary>
    public string? EnCokHasatEdilen { get; init; }

    /// <summary>Planlanan tarihi dönem içinde ve bugünden önce/bugün olan, iptal edilmemiş bakımlar.</summary>
    public int VadesiGelenBakim { get; init; }
    public int YapilanBakim { get; init; }
    public int ZamanindaYapilanBakim { get; init; }
    public int GecikenBakim { get; init; }
    public int KritikStokSayisi { get; init; }

    /// <summary>Hasatlar, grafikte gruplanmak üzere gün ve bitki bazında.</summary>
    public IReadOnlyList<HasatKaydi> Hasatlar { get; init; } = [];

    public IReadOnlyList<BakimDurumSatiri> BakimTurleri { get; init; } = [];
    public IReadOnlyList<BakimDurumSatiri> Sorumlular { get; init; } = [];
    public IReadOnlyList<BakimDurumSatiri> Seralar { get; init; } = [];

    /// <summary>Vadesi gelen bakımların yüzde kaçı yapıldı (vadesi gelen yoksa null).</summary>
    public double? TamamlamaOrani => VadesiGelenBakim == 0 ? null : (double)YapilanBakim / VadesiGelenBakim;

    /// <summary>Yapılan bakımların yüzde kaçı planlanan gün ya da öncesinde yapıldı.</summary>
    public double? ZamanindaOrani => YapilanBakim == 0 ? null : (double)ZamanindaYapilanBakim / YapilanBakim;
}

public sealed record HasatKaydi(DateTime Tarih, int BitkiTuruId, string Bitki, decimal MiktarKg);

/// <summary>Bir grup (bakım türü, sorumlu ya da sera) için bakımların duruma göre dağılımı.</summary>
public sealed record BakimDurumSatiri(string Ad, int Yapilan, int Bekleyen, int Geciken, int Iptal)
{
    public int Toplam => Yapilan + Bekleyen + Geciken + Iptal;
}

// ---------------------------------------------------------------- Yazdırılabilir rapor satırları

public sealed class BakimRaporSatiri
{
    [Display(Name = "Sera")] public required string Sera { get; init; }
    [Display(Name = "Plan tarihi")] public DateTime PlanlananTarih { get; init; }
    [Display(Name = "Bakım")] public required string BakimTuru { get; init; }
    [Display(Name = "Bitki")] public required string Bitki { get; init; }
    [Display(Name = "Sorumlu")] public string Sorumlu { get; init; } = string.Empty;
    [Display(Name = "Durum")] public required string Durum { get; init; }
    [Display(Name = "Yapıldı")] public DateTime? YapilmaTarihi { get; init; }
    [Display(Name = "Malzeme")] public string Malzeme { get; init; } = string.Empty;
}

public sealed class HasatRaporSatiri
{
    [Display(Name = "Tarih")] public DateTime HasatTarihi { get; init; }
    [Display(Name = "Bitki")] public required string Bitki { get; init; }
    [Display(Name = "Sera")] public required string Sera { get; init; }
    [Display(Name = "Miktar (kg)")] public decimal MiktarKg { get; init; }
    [Display(Name = "Kalite")] public required string Kalite { get; init; }
    [Display(Name = "Not")] public string Notlar { get; init; } = string.Empty;
}

public sealed class StokRaporSatiri
{
    [Display(Name = "Tür")] public required string Tur { get; init; }
    [Display(Name = "Malzeme")] public required string Malzeme { get; init; }
    [Display(Name = "Stok")] public decimal Stok { get; init; }
    [Display(Name = "Birim")] public required string Birim { get; init; }
    [Display(Name = "Kritik seviye")] public decimal KritikSeviye { get; init; }
    [Display(Name = "Durum")] public required string Durum { get; init; }
}
