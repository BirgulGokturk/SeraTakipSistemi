using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Bakım işlerini yapan çalışan.
/// </summary>
public class Personel : BaseEntity
{
    private string _adSoyad = string.Empty;

    [Display(Name = "Ad soyad")]
    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = value?.Trim() ?? string.Empty;
    }

    [Display(Name = "Görev")]
    public string? Gorev { get; set; }

    [Display(Name = "Telefon")]
    public string? Telefon { get; set; }

    [Display(Name = "Aktif")]
    public bool Aktif { get; set; } = true;

    [Browsable(false)]
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        if (string.IsNullOrWhiteSpace(AdSoyad))
            hatalar.Add("Ad soyad boş bırakılamaz.");
        else if (AdSoyad.Length > 100)
            hatalar.Add("Ad soyad en fazla 100 karakter olabilir.");

        if (Gorev?.Length > 50)
            hatalar.Add("Görev en fazla 50 karakter olabilir.");

        if (!string.IsNullOrWhiteSpace(Telefon))
        {
            int rakamSayisi = Telefon.Count(char.IsDigit);
            bool gecersizKarakterVar = Telefon.Any(c => !char.IsDigit(c) && " +()-".IndexOf(c) < 0);
            if (gecersizKarakterVar || rakamSayisi is < 10 or > 13)
                hatalar.Add("Telefon numarası geçerli değil (ör. 0555 123 45 67).");
        }
    }

    public override string ToString() => AdSoyad;
}
