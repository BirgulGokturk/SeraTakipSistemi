using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using SeraTakip.Entities.Abstract;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Entities.Concrete;

/// <summary>
/// Bir ekim için planlanan ya da yapılan bakım işlemi.
/// </summary>
public class BakimKaydi : BaseEntity
{
    [Browsable(false)]
    public int EkimId { get; set; }

    [Display(Name = "Ekim")]
    public Ekim Ekim { get; set; } = null!;

    [Browsable(false)]
    public int BakimTuruId { get; set; }

    [Display(Name = "Bakım türü")]
    public BakimTuru BakimTuru { get; set; } = null!;

    [Browsable(false)]
    public int? PersonelId { get; set; }

    [Display(Name = "Personel")]
    public Personel? Personel { get; set; }

    [Browsable(false)]
    public int? MalzemeId { get; set; }

    [Display(Name = "Malzeme")]
    public Malzeme? Malzeme { get; set; }

    [Display(Name = "Kullanılan miktar")]
    public decimal? KullanilanMiktar { get; set; }

    [Display(Name = "Planlanan tarih")]
    public DateTime PlanlananTarih { get; set; } = DateTime.Today;

    [Display(Name = "Yapıldığı tarih")]
    public DateTime? YapilmaTarihi { get; set; }

    [Display(Name = "Durum")]
    public BakimDurumu Durum { get; set; } = BakimDurumu.Planlandi;

    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    /// <summary>
    /// Planlanan tarihi geçtiği hâlde yapılmamış bakım (hesaplanır, veritabanına yazılmaz).
    /// </summary>
    [Display(Name = "Gecikmiş mi?")]
    public bool GecikmisMi => Durum == BakimDurumu.Planlandi && PlanlananTarih.Date < DateTime.Today;

    /// <summary>
    /// Bakımı "yapıldı" olarak işaretler.
    /// </summary>
    public void Tamamla(DateTime yapilmaTarihi, int? personelId = null)
    {
        if (Durum == BakimDurumu.Iptal)
            throw new InvalidOperationException("İptal edilmiş bir bakım tamamlanamaz.");
        if (yapilmaTarihi.Date > DateTime.Today)
            throw new ArgumentOutOfRangeException(nameof(yapilmaTarihi), "Yapılma tarihi ileri bir tarih olamaz.");

        YapilmaTarihi = yapilmaTarihi;
        if (personelId.HasValue)
            PersonelId = personelId;
        Durum = BakimDurumu.Yapildi;
    }

    protected override void DogrulamaKurallariniUygula(List<string> hatalar)
    {
        if (EkimId <= 0)
            hatalar.Add("Ekim seçilmelidir.");
        if (BakimTuruId <= 0)
            hatalar.Add("Bakım türü seçilmelidir.");
        if (Durum == BakimDurumu.Yapildi && YapilmaTarihi is null)
            hatalar.Add("Yapılmış bir bakımın yapıldığı tarih girilmelidir.");
        if (YapilmaTarihi?.Date > DateTime.Today)
            hatalar.Add("Yapıldığı tarih ileri bir tarih olamaz.");
        if (MalzemeId.HasValue && KullanilanMiktar is null or <= 0m)
            hatalar.Add("Malzeme seçildiyse kullanılan miktar sıfırdan büyük olmalıdır.");
        if (!MalzemeId.HasValue && KullanilanMiktar.HasValue)
            hatalar.Add("Kullanılan miktar girildiyse malzeme de seçilmelidir.");
        if (Aciklama?.Length > 500)
            hatalar.Add("Açıklama en fazla 500 karakter olabilir.");
    }

    public override string ToString() => $"{BakimTuru?.Ad ?? "Bakım"} – {PlanlananTarih:dd.MM.yyyy}";
}
