using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Bir ekimden alınan hasat.
/// </summary>
public class Hasat : BaseEntity
{
    [Browsable(false)]
    public int EkimId { get; set; }

    [Display(Name = "Ekim")]
    public Ekim Ekim { get; set; } = null!;

    [Display(Name = "Hasat tarihi")]
    public DateTime HasatTarihi { get; set; } = DateTime.Today;

    [Display(Name = "Miktar (kg)")]
    public decimal MiktarKg { get; set; }

    [Display(Name = "Kalite")]
    public KaliteSinifi Kalite { get; set; } = KaliteSinifi.Birinci;

    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        if (EkimId <= 0)
            hatalar.Add("Ekim seçilmelidir.");
        if (MiktarKg <= 0)
            hatalar.Add("Hasat miktarı sıfırdan büyük olmalıdır.");
        if (HasatTarihi.Date > DateTime.Today)
            hatalar.Add("Hasat tarihi ileri bir tarih olamaz.");
        if (Ekim is not null && HasatTarihi.Date < Ekim.EkimTarihi.Date)
            hatalar.Add("Hasat tarihi ekim tarihinden önce olamaz.");
        if (Notlar?.Length > 500)
            hatalar.Add("Notlar en fazla 500 karakter olabilir.");
    }
}
