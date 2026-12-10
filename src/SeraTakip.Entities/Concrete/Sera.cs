using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Bir sera (üretim alanı).
/// </summary>
public class Sera : AdliEntity
{
    public const decimal MaksimumAlanM2 = 100_000m;

    [Display(Name = "Konum")]
    public string? Konum { get; set; }

    [Display(Name = "Alan (m²)")]
    public decimal AlanM2 { get; set; }

    [Display(Name = "Sera tipi")]
    public SeraTipi Tip { get; set; } = SeraTipi.Plastik;

    [Display(Name = "Aktif")]
    public bool Aktif { get; set; } = true;

    [Browsable(false)]
    public ICollection<Ekim> Ekimler { get; set; } = new List<Ekim>();

    [Browsable(false)]
    public ICollection<OrtamOlcumu> OrtamOlcumleri { get; set; } = new List<OrtamOlcumu>();

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        base.DogrulamaKurallariniUygula(hatalar);

        if (AlanM2 <= 0)
            hatalar.Add("Sera alanı sıfırdan büyük olmalıdır.");
        else if (AlanM2 > MaksimumAlanM2)
            hatalar.Add($"Sera alanı en fazla {MaksimumAlanM2:N0} m² olabilir.");

        if (Konum?.Length > 200)
            hatalar.Add("Konum en fazla 200 karakter olabilir.");
    }
}
