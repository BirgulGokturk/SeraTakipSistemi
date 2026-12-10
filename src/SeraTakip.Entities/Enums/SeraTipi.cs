using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Enums;

public enum SeraTipi
{
    [Display(Name = "Cam sera")] Cam = 1,
    [Display(Name = "Plastik sera")] Plastik = 2,
    [Display(Name = "Alçak tünel")] AlcakTunel = 3
}
