using SeraTakip.DataAccess.Context;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;

namespace SeraTakip.DataAccess.Seed;

/// <summary>
/// Veritabanı boşsa uygulamayı denemek için örnek veriler ekler.
/// Tarihler bugüne göre hesaplanır; böylece takvimde her zaman güncel kayıtlar görünür.
/// </summary>
internal static class OrnekVeriOlusturucu
{
    public static void Olustur(SeraTakipDbContext db)
    {
        if (db.Seralar.Any())
            return;

        var bugun = DateTime.Today;
        var rastgele = new Random(42); // her seferinde aynı örnek veriler oluşsun

        // --- Seralar ---
        var seraA = new Sera { Ad = "A Blok – Cam Sera", Konum = "Kuzey parsel", AlanM2 = 1200, Tip = SeraTipi.Cam };
        var seraB = new Sera { Ad = "B Blok – Plastik Sera", Konum = "Güney parsel", AlanM2 = 800, Tip = SeraTipi.Plastik };
        var seraC = new Sera { Ad = "C Blok – Fide Serası", Konum = "Depo yanı", AlanM2 = 300, Tip = SeraTipi.Plastik };
        var seraD = new Sera { Ad = "D Blok – Alçak Tünel", Konum = "Doğu tarla", AlanM2 = 500, Tip = SeraTipi.AlcakTunel, Aktif = false };

        // --- Bitki türleri (sıcaklık °C, nem %, sulama aralığı gün, hasat süresi gün) ---
        var domates = YeniBitki("Domates", BitkiKategorisi.Sebze, 18, 27, 60, 75, 2, 80);
        var salatalik = YeniBitki("Salatalık", BitkiKategorisi.Sebze, 20, 30, 70, 90, 1, 55);
        var biber = YeniBitki("Biber", BitkiKategorisi.Sebze, 20, 28, 60, 70, 2, 75);
        var patlican = YeniBitki("Patlıcan", BitkiKategorisi.Sebze, 22, 30, 60, 70, 2, 85);
        var cilek = YeniBitki("Çilek", BitkiKategorisi.Meyve, 15, 25, 65, 75, 2, 90);
        var marul = YeniBitki("Marul", BitkiKategorisi.Yesillik, 12, 20, 60, 75, 2, 45);

        // --- Bakım türleri ---
        var sulama = new BakimTuru { Ad = "Sulama", Aciklama = "Damla sulama ile düzenli sulama", VarsayilanTekrarGun = 2, RenkKodu = "#2196F3" };
        var gubreleme = new BakimTuru { Ad = "Gübreleme", Aciklama = "Sulama suyuyla gübre verilmesi (fertigasyon)", VarsayilanTekrarGun = 7, RenkKodu = "#4CAF50" };
        var ilaclama = new BakimTuru { Ad = "İlaçlama", Aciklama = "Hastalık ve zararlılara karşı ilaçlama", VarsayilanTekrarGun = 14, RenkKodu = "#F44336" };
        var budama = new BakimTuru { Ad = "Budama", Aciklama = "Koltuk alma ve yaprak temizliği", VarsayilanTekrarGun = 10, RenkKodu = "#FF9800" };
        var kontrol = new BakimTuru { Ad = "Genel kontrol", Aciklama = "Bitki sağlığı ve zararlı kontrolü", VarsayilanTekrarGun = 7, RenkKodu = "#9C27B0" };

        // --- Personel ---
        var personeller = new[]
        {
            new Personel { AdSoyad = "Ayşe Yılmaz", Gorev = "Sera sorumlusu", Telefon = "0555 111 22 33" },
            new Personel { AdSoyad = "Mehmet Demir", Gorev = "Sulama teknisyeni", Telefon = "0555 444 55 66" },
            new Personel { AdSoyad = "Fatma Kaya", Gorev = "Ziraat mühendisi", Telefon = "0555 777 88 99" },
        };

        // --- Malzemeler ---
        var npk = YeniMalzeme("NPK 15-15-15 Gübre", MalzemeTuru.Gubre, "kg", 250, 50);
        var kalsiyum = YeniMalzeme("Kalsiyum Nitrat", MalzemeTuru.Gubre, "kg", 120, 30);
        var fungisit = YeniMalzeme("Kükürtlü Fungisit", MalzemeTuru.Ilac, "kg", 15, 5);
        var neem = YeniMalzeme("Neem Yağı (organik)", MalzemeTuru.Ilac, "lt", 4, 5); // kritik stok örneği
        var domatesFidesi = YeniMalzeme("Domates Fidesi", MalzemeTuru.Fide, "adet", 500, 100);
        var marulTohumu = YeniMalzeme("Marul Tohumu", MalzemeTuru.Tohum, "paket", 12, 5);

        // --- Ekimler ---
        var ekimler = new List<Ekim>
        {
            YeniEkim(seraA, domates, bugun.AddDays(-60), 2400, EkimDurumu.Buyuyor),
            YeniEkim(seraA, patlican, bugun.AddDays(-5), 800, EkimDurumu.Ekildi),
            YeniEkim(seraB, salatalik, bugun.AddDays(-40), 1600, EkimDurumu.Buyuyor),
            YeniEkim(seraB, biber, bugun.AddDays(-20), 1200, EkimDurumu.Buyuyor),
            YeniEkim(seraC, marul, bugun.AddDays(-50), 3000, EkimDurumu.HasatDonemi),
            YeniEkim(seraC, cilek, bugun.AddDays(-100), 900, EkimDurumu.Tamamlandi),
        };

        // --- Bakım kayıtları: devam eden ekimler için geçmiş 3 hafta ve gelecek 2 hafta ---
        foreach (var ekim in ekimler.Where(e => e.Durum != EkimDurumu.Tamamlandi))
        {
            var baslangic = EnGec(ekim.EkimTarihi, bugun.AddDays(-21));
            var bitis = bugun.AddDays(14);

            // Sulama sık yapıldığı için yalnızca son bir hafta ve önümüzdeki bir hafta
            BakimPlanla(ekim, sulama, EnGec(ekim.EkimTarihi, bugun.AddDays(-7)), bugun.AddDays(7), ekim.BitkiTuru.SulamaAraligiGun, null, null);
            BakimPlanla(ekim, gubreleme, baslangic.AddDays(1), bitis, 7, npk, 5m);
            BakimPlanla(ekim, ilaclama, baslangic.AddDays(3), bitis, 14, fungisit, 0.5m);
            BakimPlanla(ekim, kontrol, baslangic.AddDays(2), bitis, 7, null, null);
            if (ekim.BitkiTuru.Kategori == BitkiKategorisi.Sebze)
                BakimPlanla(ekim, budama, baslangic.AddDays(4), bitis, 10, null, null);
        }

        // --- Ortam ölçümleri: aktif seralar için son 14 gün, günde 4 ölçüm ---
        int[] saatler = { 0, 6, 12, 18 };
        foreach (var sera in new[] { seraA, seraB, seraC })
        {
            decimal seraFarki = sera.Tip == SeraTipi.Cam ? 1.5m : 0m;
            for (int gun = 14; gun >= 0; gun--)
            {
                foreach (int saat in saatler)
                {
                    var zaman = bugun.AddDays(-gun).AddHours(saat);
                    if (zaman > DateTime.Now)
                        continue;

                    decimal tabanSicaklik = saat switch { 0 => 17m, 6 => 15m, 12 => 26m, _ => 22m };
                    int tabanNem = saat switch { 0 => 82, 6 => 86, 12 => 62, _ => 70 };

                    sera.OrtamOlcumleri.Add(new OrtamOlcumu
                    {
                        OlcumZamani = zaman,
                        Sicaklik = Math.Round(tabanSicaklik + seraFarki + (decimal)(rastgele.NextDouble() * 4 - 2), 1),
                        Nem = Math.Clamp(tabanNem + rastgele.Next(-5, 6), 0, 100),
                        ToprakNemi = rastgele.Next(35, 61),
                    });
                }
            }
        }

        // --- Hasatlar ---
        var cilekEkimi = ekimler.Single(e => e.BitkiTuru == cilek);
        cilekEkimi.Hasatlar.Add(new Hasat { HasatTarihi = bugun.AddDays(-10), MiktarKg = 120, Kalite = KaliteSinifi.Ekstra });
        cilekEkimi.Hasatlar.Add(new Hasat { HasatTarihi = bugun.AddDays(-7), MiktarKg = 150, Kalite = KaliteSinifi.Birinci });
        cilekEkimi.Hasatlar.Add(new Hasat { HasatTarihi = bugun.AddDays(-4), MiktarKg = 140, Kalite = KaliteSinifi.Birinci });
        cilekEkimi.Hasatlar.Add(new Hasat { HasatTarihi = bugun.AddDays(-1), MiktarKg = 90, Kalite = KaliteSinifi.Ikinci, Notlar = "Sezonun son hasadı" });

        var marulEkimi = ekimler.Single(e => e.BitkiTuru == marul);
        marulEkimi.Hasatlar.Add(new Hasat { HasatTarihi = bugun.AddDays(-3), MiktarKg = 400, Kalite = KaliteSinifi.Birinci });
        marulEkimi.Hasatlar.Add(new Hasat { HasatTarihi = bugun.AddDays(-1), MiktarKg = 350, Kalite = KaliteSinifi.Birinci });

        db.Seralar.AddRange(seraA, seraB, seraC, seraD);
        db.BitkiTurleri.AddRange(domates, salatalik, biber, patlican, cilek, marul);
        db.BakimTurleri.AddRange(sulama, gubreleme, ilaclama, budama, kontrol);
        db.Personeller.AddRange(personeller);
        db.Malzemeler.AddRange(npk, kalsiyum, fungisit, neem, domatesFidesi, marulTohumu);
        db.Ekimler.AddRange(ekimler);
        db.SaveChanges();

        void BakimPlanla(Ekim ekim, BakimTuru tur, DateTime ilk, DateTime son, int aralikGun, Malzeme? malzeme, decimal? miktar)
        {
            for (var tarih = ilk.Date; tarih <= son; tarih = tarih.AddDays(aralikGun))
            {
                var kayit = new BakimKaydi
                {
                    BakimTuru = tur,
                    PlanlananTarih = tarih,
                    Malzeme = malzeme,
                    KullanilanMiktar = miktar,
                    Personel = personeller[rastgele.Next(personeller.Length)],
                };

                // Geçmiş bakımların çoğu yapılmış olsun, birkaçı gecikmiş kalsın (uyarı örneği).
                if (tarih < bugun && rastgele.NextDouble() > 0.1)
                    kayit.Tamamla(tarih.AddHours(8 + rastgele.Next(0, 9)));

                ekim.BakimKayitlari.Add(kayit);
            }
        }
    }

    private static DateTime EnGec(DateTime a, DateTime b) => a > b ? a : b;

    private static BitkiTuru YeniBitki(string ad, BitkiKategorisi kategori, decimal minSicaklik, decimal maxSicaklik,
        int minNem, int maxNem, int sulamaAraligiGun, int hasatSuresiGun) => new()
    {
        Ad = ad,
        Kategori = kategori,
        MinSicaklik = minSicaklik,
        MaxSicaklik = maxSicaklik,
        MinNem = minNem,
        MaxNem = maxNem,
        SulamaAraligiGun = sulamaAraligiGun,
        HasatSuresiGun = hasatSuresiGun,
    };

    private static Malzeme YeniMalzeme(string ad, MalzemeTuru tur, string birim, decimal stok, decimal kritikStok) => new()
    {
        Ad = ad,
        Tur = tur,
        Birim = birim,
        StokMiktari = stok,
        KritikStokSeviyesi = kritikStok,
    };

    private static Ekim YeniEkim(Sera sera, BitkiTuru bitki, DateTime ekimTarihi, int fideSayisi, EkimDurumu durum)
    {
        var ekim = new Ekim
        {
            Sera = sera,
            BitkiTuru = bitki,
            EkimTarihi = ekimTarihi,
            FideSayisi = fideSayisi,
            Durum = durum,
        };
        ekim.TahminiHasatTarihiniHesapla(bitki);
        return ekim;
    }
}
