using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SeraTakip.DataAccess.Context;
using SeraTakip.Entities.Abstract;

namespace SeraTakip.DataAccess.Repositories;

/// <summary>
/// IRepository'nin Entity Framework Core ile yazılmış hâli.
/// Her işlem kendi kısa ömürlü DbContext'ini açar; masaüstü uygulamada
/// eski (bayat) verinin takılı kalmasını önler.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly Func<SeraTakipDbContext> _contextOlustur;

    public EfRepository() : this(() => new SeraTakipDbContext())
    {
    }

    public EfRepository(Func<SeraTakipDbContext> contextOlustur)
    {
        _contextOlustur = contextOlustur;
    }

    /// <summary>Alt sınıfların kendi işlemleri için yeni bir veritabanı bağlamı (DbContext) açar.</summary>
    protected SeraTakipDbContext ContextOlustur() => _contextOlustur();

    public List<T> Listele(params Expression<Func<T, object?>>[] iliskiler) => Sorgula(null, iliskiler);

    public List<T> Filtrele(Expression<Func<T, bool>> kosul, params Expression<Func<T, object?>>[] iliskiler)
        => Sorgula(kosul, iliskiler);

    public T? Getir(int id)
    {
        using var db = _contextOlustur();
        return db.Set<T>().AsNoTracking().FirstOrDefault(e => e.Id == id);
    }

    public int Say(Expression<Func<T, bool>>? kosul = null)
    {
        using var db = _contextOlustur();
        return kosul is null ? db.Set<T>().Count() : db.Set<T>().Count(kosul);
    }

    public void Ekle(T entity)
    {
        using var db = _contextOlustur();
        // Yalnızca bu kayıt eklenir; bağlı nesneler (ör. Sera) yeniden eklenmeye çalışılmaz.
        db.Entry(entity).State = EntityState.Added;
        db.SaveChanges();
    }

    public void Guncelle(T entity)
    {
        using var db = _contextOlustur();
        db.Entry(entity).State = EntityState.Modified;
        db.SaveChanges();
    }

    public void Sil(int id)
    {
        using var db = _contextOlustur();
        var entity = db.Set<T>().Find(id)
            ?? throw new KeyNotFoundException($"{typeof(T).Name} kaydı bulunamadı (No: {id}).");
        db.Set<T>().Remove(entity);
        db.SaveChanges();
    }

    private List<T> Sorgula(Expression<Func<T, bool>>? kosul, Expression<Func<T, object?>>[] iliskiler)
    {
        using var db = _contextOlustur();
        IQueryable<T> sorgu = db.Set<T>().AsNoTracking();

        foreach (var iliski in iliskiler)
            sorgu = sorgu.Include(iliski);

        if (kosul is not null)
            sorgu = sorgu.Where(kosul);

        return sorgu.OrderBy(e => e.Id).ToList();
    }
}
