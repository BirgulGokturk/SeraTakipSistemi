using System.ComponentModel.DataAnnotations;
using System.Reflection;
using SeraTakip.Business.Models;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Business.Services;

/// <summary>
/// Raporlar ekranının grafik/özet verilerini ve yazdırılabilir raporların satırlarını hazırlar.
/// Hesaplamalar burada toplanır; arayüz yalnızca sonucu gösterir.
/// </summary>
public class RaporServisi
{
    private readonly BakimKaydiServisi _bakimServisi = new();
    private readonly HasatServisi _hasatServisi = new();
    private readonly MalzemeServisi _malzemeServisi = new();

    public AnalizOzeti AnalizGetir(RaporDonemi donem)
    {
        DateTime bugun = DateTime.Today;
        var bakimlar = DonemdekiBakimlar(donem);
        var hasatlar = DonemdekiHasatlar(donem);

        // Vadesi gelen: planlanan günü geçmiş ya da bugün olan, iptal edilmemiş bakımlar.
        var vadesiGelen = bakimlar.Where(b => b.Durum != BakimDurumu.Iptal && b.PlanlananTarih.Date <= bugun).ToList();
        var yapilan = vadesiGelen.Where(b => b.Durum == BakimDurumu.Yapildi).ToList();

        return new AnalizOzeti
        {
            Donem = donem,
            ToplamHasatKg = hasatlar.Sum(h => h.MiktarKg),
            HasatSayisi = hasatlar.Count,
            EnCokHasatEdilen = hasatlar
                .GroupBy(h => h.Ekim.BitkiTuru.Ad)
                .Select(g => (Bitki: g.Key, Kg: g.Sum(h => h.MiktarKg)))
                .OrderByDescending(x => x.Kg)
                .Select(x => x.Bitki)
                .FirstOrDefault(),
            VadesiGelenBakim = vadesiGelen.Count,
            YapilanBakim = yapilan.Count,
            ZamanindaYapilanBakim = yapilan.Count(b => b.YapilmaTarihi is DateTime t && t.Date <= b.PlanlananTarih.Date),
            GecikenBakim = bakimlar.Count(b => b.GecikmisMi),
            KritikStokSayisi = _malzemeServisi.Listele().Count(m => m.StokKritikMi),
            Hasatlar = hasatlar
                .Select(h => new HasatKaydi(h.HasatTarihi.Date, h.Ekim.BitkiTuruId, h.Ekim.BitkiTuru.Ad, h.MiktarKg))
                .ToList(),
            BakimTurleri = DurumaGoreGrupla(bakimlar, b => b.BakimTuru.Ad),
            Sorumlular = DurumaGoreGrupla(bakimlar, b => b.Personel?.AdSoyad ?? "Atanmamış"),
            Seralar = DurumaGoreGrupla(bakimlar, b => b.Ekim.Sera.Ad)
        };
    }

    /// <summary>Dönemdeki bakımlar; sera, sonra tarih sırasıyla.</summary>
    public List<BakimRaporSatiri> BakimRaporu(RaporDonemi donem) => DonemdekiBakimlar(donem)
        .OrderBy(b => b.Ekim.Sera.Ad).ThenBy(b => b.PlanlananTarih).ThenBy(b => b.BakimTuru.Ad)
        .Select(b => new BakimRaporSatiri
        {
            Sera = b.Ekim.Sera.Ad,
            PlanlananTarih = b.PlanlananTarih.Date,
            BakimTuru = b.BakimTuru.Ad,
            Bitki = b.Ekim.BitkiTuru.Ad,
            Sorumlu = b.Personel?.AdSoyad ?? string.Empty,
            Durum = b.GecikmisMi ? $"{(DateTime.Today - b.PlanlananTarih.Date).Days} gün gecikti" : Metin(b.Durum),
            YapilmaTarihi = b.YapilmaTarihi?.Date,
            Malzeme = b.Malzeme is null ? string.Empty : $"{b.Malzeme.Ad} ({b.KullanilanMiktar:#,##0.##} {b.Malzeme.Birim})"
        })
        .ToList();

    /// <summary>Dönemdeki hasatlar; bitki, sonra tarih sırasıyla.</summary>
    public List<HasatRaporSatiri> HasatRaporu(RaporDonemi donem) => DonemdekiHasatlar(donem)
        .OrderBy(h => h.Ekim.BitkiTuru.Ad).ThenBy(h => h.HasatTarihi)
        .Select(h => new HasatRaporSatiri
        {
            HasatTarihi = h.HasatTarihi.Date,
            Bitki = h.Ekim.BitkiTuru.Ad,
            Sera = h.Ekim.Sera.Ad,
            MiktarKg = h.MiktarKg,
            Kalite = Metin(h.Kalite),
            Notlar = h.Notlar ?? string.Empty
        })
        .ToList();

    /// <summary>Malzemelerin güncel stok durumu; kritik olanlar her türün başında.</summary>
    public List<StokRaporSatiri> StokRaporu() => _malzemeServisi.Listele()
        .OrderBy(m => Metin(m.Tur)).ThenByDescending(m => m.StokKritikMi).ThenBy(m => m.Ad)
        .Select(m => new StokRaporSatiri
        {
            Tur = Metin(m.Tur),
            Malzeme = m.Ad,
            Stok = m.StokMiktari,
            Birim = m.Birim,
            KritikSeviye = m.KritikStokSeviyesi,
            Durum = m.StokKritikMi ? "Kritik" : "Yeterli"
        })
        .ToList();

    private List<BakimKaydi> DonemdekiBakimlar(RaporDonemi donem) =>
        _bakimServisi.Filtrele(b => b.PlanlananTarih >= donem.Baslangic && b.PlanlananTarih < donem.BitisSonrasi);

    private List<Hasat> DonemdekiHasatlar(RaporDonemi donem) =>
        _hasatServisi.Filtrele(h => h.HasatTarihi >= donem.Baslangic && h.HasatTarihi < donem.BitisSonrasi);

    /// <summary>Bakımları verilen ada göre gruplar; en çok bakımı olan grup başta.</summary>
    private static List<BakimDurumSatiri> DurumaGoreGrupla(List<BakimKaydi> bakimlar, Func<BakimKaydi, string> anahtar) => bakimlar
        .GroupBy(anahtar)
        .Select(g => new BakimDurumSatiri(
            g.Key,
            Yapilan: g.Count(b => b.Durum == BakimDurumu.Yapildi),
            Bekleyen: g.Count(b => b.Durum == BakimDurumu.Planlandi && !b.GecikmisMi),
            Geciken: g.Count(b => b.GecikmisMi),
            Iptal: g.Count(b => b.Durum == BakimDurumu.Iptal)))
        .OrderByDescending(s => s.Toplam)
        .ThenBy(s => s.Ad)
        .ToList();

    /// <summary>Enum değerinin [Display] adını döndürür (ör. BakimDurumu.Yapildi → "Yapıldı").</summary>
    private static string Metin(Enum deger) =>
        deger.GetType().GetField(deger.ToString())?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
}
