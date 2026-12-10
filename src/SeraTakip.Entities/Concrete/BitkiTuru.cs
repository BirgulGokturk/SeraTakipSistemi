using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Yetiştirilen bitkinin türü ve ideal yetişme koşulları.
/// </summary>
public class BitkiTuru : AdliEntity
{
    [Display(Name = "Kategori")]
    public BitkiKategorisi Kategori { get; set; } = BitkiKategorisi.Sebze;

    [Display(Name = "En düşük sıcaklık (°C)")]
    public decimal MinSicaklik { get; set; }

    [Display(Name = "En yüksek sıcaklık (°C)")]
    public decimal MaxSicaklik { get; set; }

    [Display(Name = "En düşük nem (%)")]
    public int MinNem { get; set; }

    [Display(Name = "En yüksek nem (%)")]
    public int MaxNem { get; set; }

    [Display(Name = "Sulama aralığı (gün)")]
    public int SulamaAraligiGun { get; set; } = 1;

    [Display(Name = "Hasat süresi (gün)")]
    public int HasatSuresiGun { get; set; }

    [Browsable(false)]
    public ICollection<Ekim> Ekimler { get; set; } = new List<Ekim>();

    public bool SicaklikUygunMu(decimal sicaklik) => sicaklik >= MinSicaklik && sicaklik <= MaxSicaklik;

    public bool NemUygunMu(int nem) => nem >= MinNem && nem <= MaxNem;

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        base.DogrulamaKurallariniUygula(hatalar);

        if (MinSicaklik > MaxSicaklik)
            hatalar.Add("En düşük sıcaklık, en yüksek sıcaklıktan büyük olamaz.");
        if (MinSicaklik < -20 || MaxSicaklik > 50)
            hatalar.Add("Sıcaklık aralığı -20 °C ile 50 °C arasında olmalıdır.");
        if (MinNem < 0 || MaxNem > 100)
            hatalar.Add("Nem değerleri %0 ile %100 arasında olmalıdır.");
        if (MinNem > MaxNem)
            hatalar.Add("En düşük nem, en yüksek nemden büyük olamaz.");
        if (SulamaAraligiGun is < 1 or > 60)
            hatalar.Add("Sulama aralığı 1 ile 60 gün arasında olmalıdır.");
        if (HasatSuresiGun is < 1 or > 730)
            hatalar.Add("Hasat süresi 1 ile 730 gün arasında olmalıdır.");
    }
}
