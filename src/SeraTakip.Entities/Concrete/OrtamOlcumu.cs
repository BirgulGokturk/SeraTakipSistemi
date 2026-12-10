using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Seradaki sıcaklık ve nem ölçümü.
/// </summary>
public class OrtamOlcumu : BaseEntity
{
    [Browsable(false)]
    public int SeraId { get; set; }

    [Display(Name = "Sera")]
    public Sera Sera { get; set; } = null!;

    [Display(Name = "Ölçüm zamanı")]
    public DateTime OlcumZamani { get; set; } = DateTime.Now;

    [Display(Name = "Sıcaklık (°C)")]
    public decimal Sicaklik { get; set; }

    [Display(Name = "Hava nemi (%)")]
    public int Nem { get; set; }

    [Display(Name = "Toprak nemi (%)")]
    public int? ToprakNemi { get; set; }

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        if (SeraId <= 0)
            hatalar.Add("Sera seçilmelidir.");
        if (OlcumZamani > DateTime.Now.AddMinutes(5))
            hatalar.Add("Ölçüm zamanı ileri bir tarih olamaz.");
        if (Sicaklik is < -30m or > 60m)
            hatalar.Add("Sıcaklık -30 °C ile 60 °C arasında olmalıdır.");
        if (Nem is < 0 or > 100)
            hatalar.Add("Hava nemi %0 ile %100 arasında olmalıdır.");
        if (ToprakNemi is < 0 or > 100)
            hatalar.Add("Toprak nemi %0 ile %100 arasında olmalıdır.");
    }
}
