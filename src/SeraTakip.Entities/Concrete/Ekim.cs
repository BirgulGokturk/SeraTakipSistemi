using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Bir seraya belirli bir bitki türünün ekilmesi.
/// </summary>
public class Ekim : BaseEntity
{
    [Browsable(false)]
    public int SeraId { get; set; }

    [Display(Name = "Sera")]
    public Sera Sera { get; set; } = null!;

    [Browsable(false)]
    public int BitkiTuruId { get; set; }

    [Display(Name = "Bitki")]
    public BitkiTuru BitkiTuru { get; set; } = null!;

    [Display(Name = "Ekim tarihi")]
    public DateTime EkimTarihi { get; set; } = DateTime.Today;

    [Display(Name = "Fide sayısı")]
    public int FideSayisi { get; set; }

    [Display(Name = "Tahmini hasat")]
    public DateTime? TahminiHasatTarihi { get; set; }

    [Display(Name = "Durum")]
    public EkimDurumu Durum { get; set; } = EkimDurumu.Ekildi;

    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    [Browsable(false)]
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();

    [Browsable(false)]
    public ICollection<Hasat> Hasatlar { get; set; } = new List<Hasat>();

    /// <summary>
    /// Ekimden bu yana geçen gün sayısı (hesaplanır, veritabanına yazılmaz).
    /// </summary>
    [Display(Name = "Geçen gün")]
    public int GecenGun => Math.Max(0, (DateTime.Today - EkimTarihi.Date).Days);

    /// <summary>
    /// Bitki türünün hasat süresine göre tahmini hasat tarihini hesaplar.
    /// </summary>
    public void TahminiHasatTarihiniHesapla(BitkiTuru bitki)
    {
        ArgumentNullException.ThrowIfNull(bitki);
        TahminiHasatTarihi = EkimTarihi.Date.AddDays(bitki.HasatSuresiGun);
    }

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        if (SeraId <= 0)
            hatalar.Add("Sera seçilmelidir.");
        if (BitkiTuruId <= 0)
            hatalar.Add("Bitki türü seçilmelidir.");
        if (FideSayisi <= 0)
            hatalar.Add("Fide sayısı sıfırdan büyük olmalıdır.");
        if (EkimTarihi.Date > DateTime.Today.AddDays(30))
            hatalar.Add("Ekim tarihi en fazla 30 gün sonrası için planlanabilir.");
        if (TahminiHasatTarihi.HasValue && TahminiHasatTarihi.Value.Date < EkimTarihi.Date)
            hatalar.Add("Tahmini hasat tarihi ekim tarihinden önce olamaz.");
        if (Notlar?.Length > 500)
            hatalar.Add("Notlar en fazla 500 karakter olabilir.");
    }

    public override string ToString() => $"{BitkiTuru?.Ad ?? "Ekim"} – {Sera?.Ad} ({EkimTarihi:dd.MM.yyyy})";
}
