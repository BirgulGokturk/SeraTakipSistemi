using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Abstract;

/// <summary>
/// Tüm tablo sınıflarının ortak atası. Kimlik ve oluşturma tarihini tutar.
/// Doğrulama akışı burada "şablon metot" olarak tanımlanır; kuralları alt sınıflar yazar.
/// </summary>
public abstract class BaseEntity : IDogrulanabilir
{
    [Display(Name = "No")]
    public int Id { get; set; }

    [Browsable(false)]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public IReadOnlyList<string> Dogrula()
    {
        var hatalar = new List<string>();
        DogrulamaKurallariniUygula(hatalar);
        return hatalar;
    }

    /// <summary>
    /// Her alt sınıf kendi doğrulama kurallarını burada ekler (çok biçimlilik).
    /// </summary>
    protected abstract void DogrulamaKurallariniUygula(List<string> hatalar);
}
