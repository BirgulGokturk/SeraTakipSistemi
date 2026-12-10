using System.Linq.Expressions;
using SeraTakip.Business.Exceptions;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Business.Services;

// Listelerken ilişkili tabloları da getiren ve tabloya özgü iş kurallarını taşıyan servisler.

public class EkimServisi : KayitServisi<Ekim>
{
    protected override Expression<Func<Ekim, object?>>[] Iliskiler =>
    [
        e => e.Sera,
        e => e.BitkiTuru,
    ];

    /// <summary>
    /// Seçilen bitki türünün hasat süresine göre ekimin tahmini hasat tarihini doldurur.
    /// Bitki türü seçilmemişse hiçbir şey yapmaz.
    /// </summary>
    public void TahminiHasatTarihiniHesapla(Ekim ekim)
    {
        ArgumentNullException.ThrowIfNull(ekim);
        if (ekim.BitkiTuruId <= 0)
            return;

        var bitki = new KayitServisi<BitkiTuru>().Getir(ekim.BitkiTuruId);
        if (bitki is not null)
            ekim.TahminiHasatTarihiniHesapla(bitki);
    }
}

public class BakimKaydiServisi : KayitServisi<BakimKaydi>
{
    protected override Expression<Func<BakimKaydi, object?>>[] Iliskiler =>
    [
        b => b.Ekim.Sera,
        b => b.Ekim.BitkiTuru,
        b => b.BakimTuru,
        b => b.Personel,
        b => b.Malzeme,
    ];

    /// <summary>
    /// Bakımı "yapıldı" olarak işaretleyip kaydeder.
    /// </summary>
    /// <exception cref="IsKuraliException">Kayıt bulunamadığında ya da iptal edilmiş bir bakım tamamlanmak istendiğinde.</exception>
    public void Tamamla(int id, DateTime? yapilmaTarihi = null)
    {
        var kayit = Getir(id) ?? throw new IsKuraliException("Bakım kaydı bulunamadı; silinmiş olabilir.");
        if (kayit.Durum == BakimDurumu.Yapildi)
            return;

        try
        {
            kayit.Tamamla(yapilmaTarihi ?? DateTime.Today);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            throw new IsKuraliException(ex.Message, ex);
        }

        Kaydet(kayit);
    }

    /// <summary>
    /// Bakımın planlanan tarihini değiştirir (ör. takvimde sürükleyip bırakınca).
    /// </summary>
    /// <exception cref="IsKuraliException">Yapılmış ya da iptal edilmiş bir bakım taşınmak istendiğinde.</exception>
    public void TarihiDegistir(int id, DateTime yeniTarih)
    {
        var kayit = Getir(id) ?? throw new IsKuraliException("Bakım kaydı bulunamadı; silinmiş olabilir.");
        if (kayit.Durum != BakimDurumu.Planlandi)
            throw new IsKuraliException("Yalnızca planlanmış (henüz yapılmamış) bakımların tarihi değiştirilebilir.");

        kayit.PlanlananTarih = yeniTarih.Date;
        Kaydet(kayit);
    }
}

public class OrtamOlcumuServisi : KayitServisi<OrtamOlcumu>
{
    protected override Expression<Func<OrtamOlcumu, object?>>[] Iliskiler =>
    [
        o => o.Sera,
    ];
}

public class HasatServisi : KayitServisi<Hasat>
{
    protected override Expression<Func<Hasat, object?>>[] Iliskiler =>
    [
        h => h.Ekim.Sera,
        h => h.Ekim.BitkiTuru,
    ];
}

public class MalzemeServisi : KayitServisi<Malzeme>
{
    /// <summary>
    /// Malzemenin stokuna ekleme yapar (ör. yeni gelen sevkiyat).
    /// </summary>
    /// <exception cref="IsKuraliException">Kayıt bulunamadığında ya da miktar geçersiz olduğunda.</exception>
    public void StokEkle(int id, decimal miktar)
    {
        var malzeme = Getir(id) ?? throw new IsKuraliException("Malzeme bulunamadı; silinmiş olabilir.");
        try
        {
            malzeme.StokEkle(miktar);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            throw new IsKuraliException("Eklenecek miktar sıfırdan büyük olmalıdır.", ex);
        }

        Kaydet(malzeme);
    }
}
