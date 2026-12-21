using System.Linq.Expressions;
using SeraTakip.Business.Exceptions;
using SeraTakip.DataAccess.Repositories;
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

/// <summary>
/// Bakım kayıtları. Stok kuralı: bakım "yapıldı" olarak kaydedildiğinde kullanılan malzeme stoktan düşülür.
/// Yapılmış bir bakımın malzemesi ya da miktarı değiştirilirse yalnızca fark yansıtılır; bakım
/// "yapıldı" durumundan çıkarılırsa (planlandı/iptal) düşülen miktar stoğa geri eklenir.
/// Yapılmış bir bakımın kaydı silinirse stok değişmez (malzeme fiilen kullanılmıştır).
/// </summary>
public class BakimKaydiServisi : KayitServisi<BakimKaydi>
{
    private readonly IBakimKaydiRepository _bakimRepository;
    private readonly IRepository<Malzeme> _malzemeRepository;

    public BakimKaydiServisi() : this(new BakimKaydiRepository(), new EfRepository<Malzeme>())
    {
    }

    public BakimKaydiServisi(IBakimKaydiRepository bakimRepository, IRepository<Malzeme> malzemeRepository)
        : base(bakimRepository)
    {
        _bakimRepository = bakimRepository;
        _malzemeRepository = malzemeRepository;
    }

    protected override Expression<Func<BakimKaydi, object?>>[] Iliskiler =>
    [
        b => b.Ekim.Sera,
        b => b.Ekim.BitkiTuru,
        b => b.BakimTuru,
        b => b.Personel,
        b => b.Malzeme,
    ];

    /// <summary>
    /// Bakımı "yapıldı" olarak işaretleyip kaydeder; malzeme kullanıldıysa stoktan düşer.
    /// </summary>
    /// <returns>Stokta yapılan değişikliğin açıklaması; stok değişmediyse null.</returns>
    /// <exception cref="IsKuraliException">Kayıt bulunamadığında, iptal edilmiş bir bakım tamamlanmak istendiğinde ya da stok yetmediğinde.</exception>
    public string? Tamamla(int id, DateTime? yapilmaTarihi = null)
    {
        var kayit = Getir(id) ?? throw new IsKuraliException("Bakım kaydı bulunamadı; silinmiş olabilir.");
        if (kayit.Durum == BakimDurumu.Yapildi)
            return null;

        try
        {
            kayit.Tamamla(yapilmaTarihi ?? DateTime.Today);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            throw new IsKuraliException(ex.Message, ex);
        }

        Kaydet(kayit);
        return SonKayitNotu;
    }

    /// <summary>
    /// Kaydı yazmadan önce stok değişikliğini hesaplar; kayıt ve stok tek işlemde yazılır.
    /// </summary>
    protected override void Yaz(BakimKaydi kayit)
    {
        var onceki = kayit.Id == 0 ? null : Repository.Getir(kayit.Id);

        // Malzeme no → stoğa etkisi (artı: stoğa geri eklenir, eksi: stoktan düşülür)
        var etkiler = new Dictionary<int, decimal>();
        if (StoktanDuser(onceki))
            EtkiEkle(etkiler, onceki!.MalzemeId!.Value, onceki.KullanilanMiktar!.Value);
        if (StoktanDuser(kayit))
            EtkiEkle(etkiler, kayit.MalzemeId!.Value, -kayit.KullanilanMiktar!.Value);

        var degisenler = new List<Malzeme>();
        var notlar = new List<string>();
        foreach (var (malzemeId, fark) in etkiler.Where(e => e.Value != 0m))
        {
            var malzeme = _malzemeRepository.Getir(malzemeId)
                ?? throw new IsKuraliException("Seçilen malzeme bulunamadı; silinmiş olabilir.");
            notlar.Add(StokuGuncelle(malzeme, fark));
            degisenler.Add(malzeme);
        }

        _bakimRepository.StoklaBirlikteKaydet(kayit, degisenler);
        SonKayitNotu = notlar.Count == 0 ? null : string.Join(" ", notlar);
    }

    private static bool StoktanDuser(BakimKaydi? bakim) =>
        bakim is { Durum: BakimDurumu.Yapildi, MalzemeId: not null, KullanilanMiktar: > 0m };

    private static void EtkiEkle(Dictionary<int, decimal> etkiler, int malzemeId, decimal miktar) =>
        etkiler[malzemeId] = etkiler.GetValueOrDefault(malzemeId) + miktar;

    /// <summary>Malzemenin stoğunu farka göre değiştirir ve kullanıcıya gösterilecek açıklamayı döndürür.</summary>
    private static string StokuGuncelle(Malzeme malzeme, decimal fark)
    {
        if (fark > 0m)
        {
            malzeme.StokEkle(fark);
            return $"{fark:#,##0.##} {malzeme.Birim} {malzeme.Ad} stoğa geri eklendi.";
        }

        decimal gereken = -fark;
        if (gereken > malzeme.StokMiktari)
        {
            throw new IsKuraliException(
                $"Stok yetersiz: {malzeme.Ad} stoğunda {malzeme.StokMiktari:#,##0.##} {malzeme.Birim} var, " +
                $"bu bakım için {gereken:#,##0.##} {malzeme.Birim} gerekiyor. Önce Malzemeler ekranından stok girişi yapın.");
        }

        malzeme.StokDus(gereken);
        string not = $"{gereken:#,##0.##} {malzeme.Birim} {malzeme.Ad} stoktan düşüldü (kalan {malzeme.StokMiktari:#,##0.##} {malzeme.Birim}).";
        return malzeme.StokKritikMi ? not + " Stok kritik seviyede, sipariş verilmeli." : not;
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
