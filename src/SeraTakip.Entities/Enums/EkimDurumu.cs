using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Enums;

public enum EkimDurumu
{
    [Display(Name = "Ekildi")] Ekildi = 1,
    [Display(Name = "Büyüyor")] Buyuyor = 2,
    [Display(Name = "Hasat döneminde")] HasatDonemi = 3,
    [Display(Name = "Tamamlandı")] Tamamlandi = 4,
    [Display(Name = "İptal")] Iptal = 5
}
