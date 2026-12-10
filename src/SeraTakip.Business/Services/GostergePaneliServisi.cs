using SeraTakip.Business.Models;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Business.Services;

/// <summary>
/// Gösterge panelindeki özet bilgileri hesaplar.
/// Arayüz yalnızca hazır sonucu gösterir; kurallar burada toplanır.
/// </summary>
public class GostergePaneliServisi
{
    /// <summary>Satır kaydırılırken "18–27 °C" gibi aralıkların bölünmemesi için kullanılan boşluk.</summary>
    private const char Bolunmez = '\u00A0';

    /// <summary>Kaç gün içindeki tahmini hasatlar "yaklaşan" sayılır.</summary>
    public const int YaklasanHasatGunu = 14;

    private readonly KayitServisi<Sera> _seraServisi = new();
    private readonly EkimServisi _ekimServisi = new();
    private readonly BakimKaydiServisi _bakimServisi = new();
    private readonly KayitServisi<Malzeme> _malzemeServisi = new();
    private readonly HasatServisi _hasatServisi = new();
    private readonly OrtamOlcumuServisi _olcumServisi = new();

    public GostergeOzeti OzetGetir(int grafikGunSayisi = 7)
    {
        DateTime bugun = DateTime.Today;
        DateTime yarin = bugun.AddDays(1);
        DateTime ayBasi = new(bugun.Year, bugun.Month, 1);

        var seralar = _seraServisi.Filtrele(s => s.Aktif);
        var aktifEkimler = _ekimServisi.Filtrele(e =>
            e.Durum == EkimDurumu.Ekildi || e.Durum == EkimDurumu.Buyuyor || e.Durum == EkimDurumu.HasatDonemi);

        var bekleyenBakimlar = _bakimServisi
            .Filtrele(b => b.Durum == BakimDurumu.Planlandi && b.PlanlananTarih < yarin)
            .OrderBy(b => b.PlanlananTarih)
            .ToList();

        int bugunTamamlanan = _bakimServisi.Say(b =>
            b.Durum == BakimDurumu.Yapildi && b.YapilmaTarihi >= bugun && b.YapilmaTarihi < yarin);

        int kritikStok = _malzemeServisi.Listele().Count(m => m.StokKritikMi);
        decimal buAyHasat = _hasatServisi.Filtrele(h => h.HasatTarihi >= ayBasi).Sum(h => h.MiktarKg);

        // Sera durumları için son 30 günün ölçümleri yeterli; grafik bunun son günlerini kullanır.
        DateTime otuzGunOnce = bugun.AddDays(-30);
        var olcumler = _olcumServisi.Filtrele(o => o.OlcumZamani >= otuzGunOnce);

        var seraDurumlari = seralar
            .Select(sera => SeraDurumuOlustur(
                sera,
                aktifEkimler.Where(e => e.SeraId == sera.Id).ToList(),
                olcumler.Where(o => o.SeraId == sera.Id).MaxBy(o => o.OlcumZamani)))
            .ToList();

        var yaklasanHasatlar = aktifEkimler
            .Where(e => e.TahminiHasatTarihi.HasValue && e.TahminiHasatTarihi.Value.Date <= bugun.AddDays(YaklasanHasatGunu))
            .OrderBy(e => e.TahminiHasatTarihi)
            .Select(e => new YaklasanHasat
            {
                EkimId = e.Id,
                Bitki = e.BitkiTuru.Ad,
                Sera = e.Sera.Ad,
                TahminiHasatTarihi = e.TahminiHasatTarihi!.Value.Date,
                KalanGun = (e.TahminiHasatTarihi!.Value.Date - bugun).Days
            })
            .ToList();

        DateTime grafikBaslangic = bugun.AddDays(-(grafikGunSayisi - 1));
        var sonOlcumler = olcumler
            .Where(o => o.OlcumZamani >= grafikBaslangic)
            .OrderBy(o => o.OlcumZamani)
            .Select(o => new OlcumNoktasi(o.Sera.Ad, o.OlcumZamani, o.Sicaklik, o.Nem))
            .ToList();

        return new GostergeOzeti
        {
            AktifSeraSayisi = seralar.Count,
            AktifEkimSayisi = aktifEkimler.Count,
            ToplamFideSayisi = aktifEkimler.Sum(e => e.FideSayisi),
            BugunkuBakimSayisi = bekleyenBakimlar.Count(b => b.PlanlananTarih.Date == bugun),
            BugunTamamlananBakimSayisi = bugunTamamlanan,
            GecikenBakimSayisi = bekleyenBakimlar.Count(b => b.GecikmisMi),
            KritikStokSayisi = kritikStok,
            BuAyHasatKg = buAyHasat,
            YaklasanHasatSayisi = yaklasanHasatlar.Count,
            UyariVerenSeraSayisi = seraDurumlari.Count(s => s.Uygunluk == OrtamUygunlugu.Uyari),
            BekleyenIsler = bekleyenBakimlar.Select(b => new BekleyenIs
            {
                BakimKaydiId = b.Id,
                PlanlananTarih = b.PlanlananTarih,
                BakimTuru = b.BakimTuru.Ad,
                RenkKodu = b.BakimTuru.RenkKodu,
                Bitki = b.Ekim.BitkiTuru.Ad,
                Sera = b.Ekim.Sera.Ad,
                Personel = b.Personel?.AdSoyad ?? "Atanmadı",
                GecikmeGun = Math.Max(0, (bugun - b.PlanlananTarih.Date).Days)
            }).ToList(),
            SeraDurumlari = seraDurumlari,
            YaklasanHasatlar = yaklasanHasatlar,
            SonOlcumler = sonOlcumler
        };
    }

    /// <summary>
    /// Seranın son ölçümünü, içindeki bitkilerin ideal sıcaklık ve nem aralıklarıyla karşılaştırır.
    /// </summary>
    private static SeraDurumu SeraDurumuOlustur(Sera sera, List<Ekim> ekimler, OrtamOlcumu? sonOlcum)
    {
        var bitkiler = ekimler.Select(e => e.BitkiTuru).DistinctBy(b => b.Id).ToList();
        string bitkiMetni = bitkiler.Count == 0 ? "Ekili bitki yok" : string.Join(", ", bitkiler.Select(b => b.Ad));

        if (sonOlcum is null)
        {
            return new SeraDurumu
            {
                SeraId = sera.Id,
                SeraAdi = sera.Ad,
                Bitkiler = bitkiMetni,
                Degerlendirme = "Son 30 günde ölçüm yok",
                Uygunluk = OrtamUygunlugu.VeriYok
            };
        }

        // Her bitki için tek satır: "Domates: sıcaklık düşük (ideal 18–27 °C), nem yüksek (ideal %60–75)"
        var sorunlar = new List<string>();
        foreach (var bitki in bitkiler)
        {
            var bitkiSorunlari = new List<string>(2);
            if (!bitki.SicaklikUygunMu(sonOlcum.Sicaklik))
            {
                string yon = sonOlcum.Sicaklik < bitki.MinSicaklik ? "düşük" : "yüksek";
                bitkiSorunlari.Add($"sıcaklık {yon} (ideal{Bolunmez}{bitki.MinSicaklik:0.#}–{bitki.MaxSicaklik:0.#}{Bolunmez}°C)");
            }

            if (!bitki.NemUygunMu(sonOlcum.Nem))
            {
                string yon = sonOlcum.Nem < bitki.MinNem ? "düşük" : "yüksek";
                bitkiSorunlari.Add($"nem {yon} (ideal{Bolunmez}%{bitki.MinNem}–{bitki.MaxNem})");
            }

            if (bitkiSorunlari.Count > 0)
                sorunlar.Add($"{bitki.Ad}: {string.Join(", ", bitkiSorunlari)}");
        }

        return new SeraDurumu
        {
            SeraId = sera.Id,
            SeraAdi = sera.Ad,
            Bitkiler = bitkiMetni,
            SonOlcumZamani = sonOlcum.OlcumZamani,
            Sicaklik = sonOlcum.Sicaklik,
            Nem = sonOlcum.Nem,
            Degerlendirme = sorunlar.Count == 0
                ? (bitkiler.Count == 0 ? "Ekili bitki yok" : "Koşullar uygun")
                : string.Join(Environment.NewLine, sorunlar),
            Uygunluk = sorunlar.Count == 0 ? OrtamUygunlugu.Uygun : OrtamUygunlugu.Uyari
        };
    }
}
