using System.Linq.Expressions;
using SeraTakip.Entities.Abstract;

namespace SeraTakip.DataAccess.Repositories;

/// <summary>
/// Tüm tablolar için ortak veri erişim işlemleri (generic).
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>Tüm kayıtları, istenen ilişkili tablolarla birlikte getirir.</summary>
    List<T> Listele(params Expression<Func<T, object?>>[] iliskiler);

    /// <summary>Koşula uyan kayıtları, istenen ilişkili tablolarla birlikte getirir.</summary>
    List<T> Filtrele(Expression<Func<T, bool>> kosul, params Expression<Func<T, object?>>[] iliskiler);

    T? Getir(int id);

    int Say(Expression<Func<T, bool>>? kosul = null);

    void Ekle(T entity);

    void Guncelle(T entity);

    void Sil(int id);
}
