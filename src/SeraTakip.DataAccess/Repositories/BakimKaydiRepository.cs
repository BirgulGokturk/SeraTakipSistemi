using Microsoft.EntityFrameworkCore;
using SeraTakip.DataAccess.Context;
using SeraTakip.Entities.Concrete;

namespace SeraTakip.DataAccess.Repositories;

/// <summary>
/// Bakım kayıtlarına özgü veri erişimi. Ortak işlemler <see cref="IRepository{T}"/>'den gelir.
/// </summary>
public interface IBakimKaydiRepository : IRepository<BakimKaydi>
{
    /// <summary>
    /// Bakım kaydını ekler ya da günceller; stoğu değişen malzemelerin yeni stok miktarlarını da
    /// aynı anda yazar. İkisi tek bir işlemde (transaction) kaydedilir: biri başarısız olursa hiçbiri yazılmaz.
    /// </summary>
    void StoklaBirlikteKaydet(BakimKaydi kayit, IReadOnlyCollection<Malzeme> stoguDegisenler);
}

public class BakimKaydiRepository : EfRepository<BakimKaydi>, IBakimKaydiRepository
{
    public BakimKaydiRepository()
    {
    }

    public BakimKaydiRepository(Func<SeraTakipDbContext> contextOlustur) : base(contextOlustur)
    {
    }

    public void StoklaBirlikteKaydet(BakimKaydi kayit, IReadOnlyCollection<Malzeme> stoguDegisenler)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        ArgumentNullException.ThrowIfNull(stoguDegisenler);

        using var db = ContextOlustur();

        // Malzemenin yalnızca stok miktarı güncellenir; adı, birimi gibi diğer bilgilerine dokunulmaz.
        foreach (var malzeme in stoguDegisenler)
        {
            var kayitli = db.Malzemeler.Find(malzeme.Id)
                ?? throw new KeyNotFoundException($"Malzeme bulunamadı (No: {malzeme.Id}).");
            kayitli.StokMiktari = malzeme.StokMiktari;
        }

        db.Entry(kayit).State = kayit.Id == 0 ? EntityState.Added : EntityState.Modified;

        // SaveChanges tüm değişiklikleri tek bir veritabanı işleminde (transaction) yazar.
        db.SaveChanges();
    }
}
