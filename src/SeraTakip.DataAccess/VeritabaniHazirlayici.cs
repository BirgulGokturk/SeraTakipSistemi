using Microsoft.EntityFrameworkCore;
using SeraTakip.DataAccess.Context;
using SeraTakip.DataAccess.Seed;

namespace SeraTakip.DataAccess;

public static class VeritabaniHazirlayici
{
    /// <summary>
    /// Bekleyen migration'ları uygular (veritabanı yoksa oluşturur);
    /// veritabanı boşsa örnek verileri ekler.
    /// </summary>
    public static void Hazirla(bool ornekVeriEkle = true)
    {
        using var db = new SeraTakipDbContext();
        db.Database.Migrate();

        if (ornekVeriEkle)
            OrnekVeriOlusturucu.Olustur(db);
    }
}
