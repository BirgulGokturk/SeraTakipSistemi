using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SeraTakip.Business.Exceptions;
using SeraTakip.DataAccess.Repositories;
using SeraTakip.Entities.Abstract;

namespace SeraTakip.Business.Services;

/// <summary>
/// Tüm tablolar için ortak iş kuralları: listeleme, doğrulayarak kaydetme ve silme.
/// İlişkili tabloları birlikte getirmesi gereken servisler <see cref="Iliskiler"/>'i ezer (override).
/// </summary>
public class KayitServisi<T> where T : BaseEntity
{
    public KayitServisi() : this(new EfRepository<T>())
    {
    }

    public KayitServisi(IRepository<T> repository)
    {
        Repository = repository;
    }

    protected IRepository<T> Repository { get; }

    /// <summary>
    /// Listelerken birlikte yüklenecek ilişkili tablolar. Varsayılan: hiçbiri.
    /// </summary>
    protected virtual Expression<Func<T, object?>>[] Iliskiler => [];

    public List<T> Listele() => Repository.Listele(Iliskiler);

    public List<T> Filtrele(Expression<Func<T, bool>> kosul) => Repository.Filtrele(kosul, Iliskiler);

    public T? Getir(int id) => Repository.Getir(id);

    public int Say(Expression<Func<T, bool>>? kosul = null) => Repository.Say(kosul);

    /// <summary>
    /// Nesneyi doğrular; yeni ise ekler, değilse günceller.
    /// </summary>
    /// <exception cref="GecersizVeriException">Doğrulama kuralları sağlanmadığında.</exception>
    /// <exception cref="IsKuraliException">Veritabanı kaydı reddettiğinde (ör. aynı ad).</exception>
    public virtual void Kaydet(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        SonKayitNotu = null;

        var hatalar = entity.Dogrula();
        if (hatalar.Count > 0)
            throw new GecersizVeriException(hatalar);

        try
        {
            Yaz(entity);
        }
        catch (DbUpdateException ex)
        {
            throw new IsKuraliException("Kayıt kaydedilemedi. Aynı ada sahip başka bir kayıt olabilir.", ex);
        }
    }

    /// <summary>
    /// Kaydetme sonrasında kullanıcıya gösterilecek ek bilgi (ör. stoktan düşülen miktar). Yoksa null.
    /// </summary>
    public string? SonKayitNotu { get; protected set; }

    /// <summary>
    /// Doğrulanmış nesneyi veritabanına yazar: yeni ise ekler, değilse günceller.
    /// Kayıtla birlikte başka tabloları da güncellemesi gereken servisler bu metodu ezer (override).
    /// </summary>
    protected virtual void Yaz(T entity)
    {
        if (entity.Id == 0)
            Repository.Ekle(entity);
        else
            Repository.Guncelle(entity);
    }

    /// <exception cref="IsKuraliException">Kayda bağlı başka kayıtlar olduğunda.</exception>
    public virtual void Sil(int id)
    {
        try
        {
            Repository.Sil(id);
        }
        catch (DbUpdateException ex)
        {
            throw new IsKuraliException("Bu kayda bağlı başka kayıtlar olduğu için silinemez.", ex);
        }
    }
}
