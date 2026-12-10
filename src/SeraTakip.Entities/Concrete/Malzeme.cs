using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Bakımda kullanılan gübre, ilaç, tohum gibi malzemeler ve stokları.
/// </summary>
public class Malzeme : AdliEntity
{
    [Display(Name = "Tür")]
    public MalzemeTuru Tur { get; set; } = MalzemeTuru.Gubre;

    [Display(Name = "Birim")]
    public string Birim { get; set; } = "kg";

    [Display(Name = "Stok")]
    public decimal StokMiktari { get; set; }

    [Display(Name = "Kritik stok")]
    public decimal KritikStokSeviyesi { get; set; }

    /// <summary>
    /// Stok kritik seviyenin altına indiyse true (hesaplanır, veritabanına yazılmaz).
    /// </summary>
    [Display(Name = "Stok kritik mi?")]
    public bool StokKritikMi => StokMiktari <= KritikStokSeviyesi;

    [Browsable(false)]
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();

    public void StokEkle(decimal miktar)
    {
        if (miktar <= 0)
            throw new ArgumentOutOfRangeException(nameof(miktar), "Eklenecek miktar sıfırdan büyük olmalıdır.");
        StokMiktari += miktar;
    }

    public void StokDus(decimal miktar)
    {
        if (miktar <= 0)
            throw new ArgumentOutOfRangeException(nameof(miktar), "Düşülecek miktar sıfırdan büyük olmalıdır.");
        if (miktar > StokMiktari)
            throw new InvalidOperationException($"Yetersiz stok: {Ad} için {StokMiktari:N2} {Birim} var.");
        StokMiktari -= miktar;
    }

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        base.DogrulamaKurallariniUygula(hatalar);

        if (string.IsNullOrWhiteSpace(Birim))
            hatalar.Add("Birim boş bırakılamaz.");
        else if (Birim.Length > 20)
            hatalar.Add("Birim en fazla 20 karakter olabilir.");
        if (StokMiktari < 0)
            hatalar.Add("Stok miktarı negatif olamaz.");
        if (KritikStokSeviyesi < 0)
            hatalar.Add("Kritik stok seviyesi negatif olamaz.");
    }
}
