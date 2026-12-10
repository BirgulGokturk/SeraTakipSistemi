using DevExpress.Utils.Svg;
using SeraTakip.Business.Services;
using SeraTakip.Entities.Abstract;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Moduller.Alanlar;

namespace SeraTakip.UI.Moduller;

/// <summary>Listede gösterilecek bir sütun. Alan "Ekim.Sera.Ad" gibi iç içe olabilir.</summary>
internal sealed record KolonTanimi(string Alan, string? Baslik = null, int? Genislik = null)
{
    /// <summary>Durum etiketinin (rozet) gösterildiği hesaplanan sütunun adı.</summary>
    public const string RozetAlani = "_Rozet";

    public static KolonTanimi Rozet(string baslik = "Durum", int genislik = 130) => new(RozetAlani, baslik, genislik);
}

/// <summary>Listenin üstündeki hızlı filtre düğmesi (ör. "Geciken").</summary>
internal sealed record HizliFiltre<T>(string Ad, Func<T, bool> Kosul);

/// <summary>Seçili kayıt üzerinde çalışan ek işlem (ör. "Yapıldı olarak işaretle").</summary>
internal sealed record EkIslem<T>(string Metin, SvgImage Ikon, Func<T, bool> UygunMu, Func<T, IWin32Window, string?> Calistir);

/// <summary>
/// Bir kayıt ekranının (ör. Seralar) tüm ayarları: başlık, sütunlar, form alanları, filtreler...
/// <see cref="KayitModulu{T}"/> bu tanıma bakarak ekranı kendisi oluşturur;
/// böylece dokuz tablo için ayrı ayrı form yazmak gerekmez.
/// </summary>
internal sealed class ModulTanimi<T> where T : BaseEntity, new()
{
    public required string Baslik { get; init; }

    public required string Aciklama { get; init; }

    public required SvgImage Ikon { get; init; }

    /// <summary>Kaydın tekil adı, küçük harfle (ör. "sera", "bakım kaydı").</summary>
    public required string TekilAd { get; init; }

    public required Func<KayitServisi<T>> ServisOlustur { get; init; }

    public required IReadOnlyList<KolonTanimi> Kolonlar { get; init; }

    public required IReadOnlyList<AlanTanimi> Alanlar { get; init; }

    public IReadOnlyList<HizliFiltre<T>> Filtreler { get; init; } = [];

    public IReadOnlyList<EkIslem<T>> EkIslemler { get; init; } = [];

    /// <summary>Durum sütununda gösterilecek etiket; Kritik ve Pasif satırların rengi de buna göre belirlenir.</summary>
    public Func<T, Rozet>? Rozet { get; init; }

    /// <summary>Verilen sütunda metnin soluna kaydın rengini (#RRGGBB) gösteren bir nokta çizilir.</summary>
    public (string Alan, Func<T, string?> RenkKodu)? RenkNoktasi { get; init; }

    /// <summary>Kaydı onay mesajlarında anlatan metin. Varsayılan: ToString().</summary>
    public Func<T, string>? KayitMetni { get; init; }

    /// <summary>Bir form alanı değiştiğinde çalışır (ör. tahmini hasat tarihini hesaplamak için).
    /// Kayıtta başka bir alanı değiştirdiyse true döndürür; form yeniden doldurulur.</summary>
    public Func<T, string, bool>? AlanDegistiginde { get; init; }

    /// <summary>Silme onayında gösterilecek ek uyarı (ör. bağlı kayıtların da silineceği).</summary>
    public string? SilmeUyarisi { get; init; }

    /// <summary>Altında toplam gösterilecek sayısal sütun ve biçimi (ör. "Toplam: {0:#,##0.##} kg").</summary>
    public (string Alan, string Bicim)? Toplam { get; init; }

    /// <summary>Varsayılan sıralama.</summary>
    public (string Alan, bool Azalan)? Siralama { get; init; }
}
