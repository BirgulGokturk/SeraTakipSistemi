using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using SeraTakip.Entities.Abstract;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Bakım işleminin türü: sulama, gübreleme, ilaçlama, budama vb.
/// </summary>
public class BakimTuru : AdliEntity
{
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Varsayılan tekrar (gün)")]
    public int VarsayilanTekrarGun { get; set; }

    /// <summary>
    /// Bakım takviminde kullanılacak renk (#RRGGBB).
    /// </summary>
    [Display(Name = "Renk")]
    public string RenkKodu { get; set; } = "#4CAF50";

    [Browsable(false)]
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        base.DogrulamaKurallariniUygula(hatalar);

        if (VarsayilanTekrarGun is < 0 or > 365)
            hatalar.Add("Varsayılan tekrar 0 ile 365 gün arasında olmalıdır.");
        if (!Regex.IsMatch(RenkKodu ?? string.Empty, "^#[0-9A-Fa-f]{6}$"))
            hatalar.Add("Renk kodu #RRGGBB biçiminde olmalıdır (ör. #4CAF50).");
        if (Aciklama?.Length > 300)
            hatalar.Add("Açıklama en fazla 300 karakter olabilir.");
    }
}
