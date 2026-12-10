using System.ComponentModel.DataAnnotations;

namespace SeraTakip.Entities.Abstract;

/// <summary>
/// "Ad" alanı olan tablolar için ortak ata (Sera, BitkiTuru, BakimTuru, Malzeme).
/// </summary>
public abstract class AdliEntity : BaseEntity
{
    public const int AdMaksimumUzunluk = 100;

    private string _ad = string.Empty;

    [Display(Name = "Ad")]
    public string Ad
    {
        get => _ad;
        set => _ad = value?.Trim() ?? string.Empty;
    }

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        if (string.IsNullOrWhiteSpace(Ad))
            hatalar.Add("Ad boş bırakılamaz.");
        else if (Ad.Length > AdMaksimumUzunluk)
            hatalar.Add($"Ad en fazla {AdMaksimumUzunluk} karakter olabilir.");
    }

    public override string ToString() => Ad;
}
