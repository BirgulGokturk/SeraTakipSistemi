using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Enums;

public enum BakimDurumu
{
    [Display(Name = "Planlandı")] Planlandi = 1,
    [Display(Name = "Yapıldı")] Yapildi = 2,
    [Display(Name = "İptal")] Iptal = 3
}
