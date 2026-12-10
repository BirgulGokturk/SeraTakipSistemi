using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Enums;

public enum KaliteSinifi
{
    [Display(Name = "Ekstra")] Ekstra = 1,
    [Display(Name = "1. sınıf")] Birinci = 2,
    [Display(Name = "2. sınıf")] Ikinci = 3
}
