using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Enums;

public enum BitkiKategorisi
{
    [Display(Name = "Sebze")] Sebze = 1,
    [Display(Name = "Meyve")] Meyve = 2,
    [Display(Name = "Yeşillik")] Yesillik = 3,
    [Display(Name = "Süs bitkisi")] SusBitkisi = 4
}
