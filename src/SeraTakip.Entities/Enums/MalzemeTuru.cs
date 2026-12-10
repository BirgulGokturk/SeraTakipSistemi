using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Enums;

public enum MalzemeTuru
{
    [Display(Name = "Gübre")] Gubre = 1,
    [Display(Name = "İlaç")] Ilac = 2,
    [Display(Name = "Tohum")] Tohum = 3,
    [Display(Name = "Fide")] Fide = 4,
    [Display(Name = "Diğer")] Diger = 5
}
