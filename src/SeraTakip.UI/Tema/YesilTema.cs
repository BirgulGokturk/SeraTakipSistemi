using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace SeraTakip.UI.Tema;

/// <summary>
/// Uygulamanın sera temasına uygun yeşil renk paleti.
/// DevExpress WXI temasının varsayılan (mavi) paleti kopyalanır, vurgu renkleri yeşile çevrilir.
/// </summary>
internal static class YesilTema
{
    private const string TemaAdi = "WXI";
    private const string PaletAdi = "Sera Yeşili";

    // Yeşil tonları (koyudan açığa)
    public static readonly Color Koyu = Renk("#1B5E20");
    public static readonly Color Ana = Renk("#2E7D32");
    public static readonly Color Orta = Renk("#43A047");
    public static readonly Color Acik = Renk("#A5D6A7");
    public static readonly Color CokAcik = Renk("#E8F3E9");

    // Yüzeyler ve yazılar
    public static readonly Color Zemin = Renk("#F2F6F2");
    public static readonly Color Kart = Color.White;
    public static readonly Color Cizgi = Renk("#DCE5DC");
    public static readonly Color Yazi = Renk("#1E2B1F");
    public static readonly Color SolukYazi = Renk("#5F6B60");

    // Durum renkleri (yazı ve zemin çiftleri)
    public static readonly Color Basarili = Renk("#2E7D32");
    public static readonly Color BasariliZemin = Renk("#E3F1E4");
    public static readonly Color Bilgi = Renk("#1565C0");
    public static readonly Color BilgiZemin = Renk("#E5EFFA");
    public static readonly Color Uyari = Renk("#A85A00");
    public static readonly Color UyariZemin = Renk("#FFF1DC");
    public static readonly Color Kritik = Renk("#C62828");
    public static readonly Color KritikZemin = Renk("#FDE9E7");
    public static readonly Color Pasif = Renk("#6F786F");
    public static readonly Color PasifZemin = Renk("#ECEFEC");

    /// <summary>
    /// Grafik serileri (seralar, bitkiler...) için kategorik renkler. Sıra sabittir ve bu sırayla
    /// renk körlüğü (protan/deutan/tritan) ve normal görüş ayrışma denetimlerinden geçmiştir;
    /// sıra değiştirilirse yeniden denetlenmelidir. Yeşil tonlar birbirine çok yakın olduğu için
    /// tema yeşilleri yerine ayrışan tonlar seçildi.
    /// </summary>
    public static readonly Color[] GrafikRenkleri =
    [
        Renk("#257DE0"), Renk("#F47230"), Renk("#00B894"), Renk("#F2A600"),
        Renk("#EE7FAC"), Renk("#008A17"), Renk("#6A4CE2"), Renk("#EC4647")
    ];

    public static void Uygula()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
        WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent;
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        var skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
        var palet = (SvgPalette)skin.SvgPalettes[Skin.DefaultSkinPaletteName].Clone();

        // Zeminlere çok hafif yeşil bir ton verilir.
        Ayarla(palet, "Background 100", "#FAFCFA");
        Ayarla(palet, "Background 0", "#F2F6F2");
        Ayarla(palet, "Background -100", "#EAF1EA");
        Ayarla(palet, "Background -200", "#E1EBE2");

        // Üzerine gelinen ve seçilen satır/öğe tonları
        Ayarla(palet, "Edit Background -100", "#EAF4EB");
        Ayarla(palet, "Edit Background -200", "#DDEEDF");

        // Vurgu (mavi yerine yeşil)
        foreach (var grup in new[] { "Primary", "Secondary" })
        {
            Ayarla(palet, $"{grup} Background 0", "#2E7D32");
            Ayarla(palet, $"{grup} Background -100", "#276C2B");
            Ayarla(palet, $"{grup} Background -200", "#1B5E20");
            Ayarla(palet, $"{grup} Foreground 25", "#8BC78F");
        }

        Ayarla(palet, "Primary Background 100", "#C8E6C9");
        Ayarla(palet, "Green", "#2E7D32");
        Ayarla(palet, "Blue", "#1976D2");

        skin.CustomSvgPalettes.Add(new SvgPaletteKey(skin.CustomSvgPalettes.Count, PaletAdi), palet);
        UserLookAndFeel.Default.SetSkinStyle(TemaAdi, PaletAdi);
    }

    public static Color Renk(string html) => ColorTranslator.FromHtml(html);

    /// <summary>"#RRGGBB" metnini renge çevirir; geçersizse varsayılan rengi döndürür.</summary>
    public static Color RenkOku(string? html, Color varsayilan)
    {
        try
        {
            return string.IsNullOrWhiteSpace(html) ? varsayilan : ColorTranslator.FromHtml(html);
        }
        catch (Exception)
        {
            return varsayilan;
        }
    }

    private static void Ayarla(SvgPalette palet, string renkAdi, string html)
    {
        var renk = palet.Colors.Cast<SvgColor>().FirstOrDefault(c => c.Name == renkAdi);
        if (renk is not null)
            renk.Value = Renk(html);
    }
}
