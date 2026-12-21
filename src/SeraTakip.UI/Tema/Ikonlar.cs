using System.Text;
using DevExpress.Images;
using DevExpress.Utils;
using DevExpress.Utils.Svg;

namespace SeraTakip.UI.Tema;

/// <summary>
/// Uygulamada kullanılan SVG ikonlar. Çoğu DevExpress'in hazır ikon kütüphanesinden gelir;
/// seraya özgü olanlar (sera, fide, yaprak, hasat sepeti) burada çizilmiştir.
/// Sınıf adları (Black, Green, ...) temanın paletine göre renklendirilir.
/// </summary>
internal static class Ikonlar
{
    private static readonly Dictionary<string, SvgImage> Onbellek = new();

    // DevExpress kütüphanesinden
    public static SvgImage GostergePaneli => Hazir("business%20objects/bo_dashboard");
    public static SvgImage BakimPlani => Hazir("icon%20builder/actions_calendar");
    public static SvgImage OrtamOlcumu => Hazir("icon%20builder/weather_temperature");
    public static SvgImage BakimTuru => Hazir("business%20objects/bo_category");
    public static SvgImage Personel => Hazir("business%20objects/bo_employee");
    public static SvgImage Malzeme => Hazir("icon%20builder/shopping_package");
    public static SvgImage Ekle => Hazir("icon%20builder/actions_add");
    public static SvgImage Sil => Hazir("icon%20builder/actions_trash");
    public static SvgImage Yenile => Hazir("icon%20builder/actions_refresh");
    public static SvgImage Excel => Hazir("export/exporttoxlsx");
    public static SvgImage Yazdir => Hazir("print/print");
    public static SvgImage Kaydet => Hazir("save/save");
    public static SvgImage Vazgec => Hazir("icon%20builder/actions_rollback");
    public static SvgImage Tamamla => Hazir("icon%20builder/actions_checkcircled");
    public static SvgImage Uyari => Hazir("icon%20builder/security_warningcircled1");
    public static SvgImage Sicaklik => Hazir("icon%20builder/weather_temperature");
    public static SvgImage Nem => Hazir("icon%20builder/weather_humidity");
    public static SvgImage Takvim => Hazir("outlook%20inspired/today");
    public static SvgImage Rapor => Hazir("business%20objects/bo_report");
    public static SvgImage Pdf => Hazir("export/exporttopdf");
    public static SvgImage Grafik => Hazir("icon%20builder/business_piechart");
    public static SvgImage Onceki => Hazir("arrows/prev");
    public static SvgImage Sonraki => Hazir("arrows/next");
    public static SvgImage Ac => Hazir("icon%20builder/actions_arrow2right");
    public static SvgImage Gonder => Hazir("icon%20builder/actions_send");
    public static SvgImage Anahtar => Hazir("icon%20builder/security_key");
    public static SvgImage Fikir => Hazir("icon%20builder/business_idea");
    public static SvgImage Ayarlar => Hazir("hybriddemoicons/bottompanel/hybriddemo_settings");
    public static SvgImage Temizle => Hazir("icon%20builder/actions_clear");
    public static SvgImage Durdur => Hazir("icon%20builder/security_stop");
    public static SvgImage Belge => Hazir("icon%20builder/actions_comment");

    // Seraya özgü çizimler (32x32)
    public static SvgImage Sera => Ozel(nameof(Sera), """
        <path class="Green" d="M16 3 L2 13 L2 29 L30 29 L30 13 Z"/>
        <path class="White" d="M5 15 H14.5 V20.5 H5 Z M17.5 15 H27 V20.5 H17.5 Z M5 22.5 H14.5 V26.5 H5 Z M20 22.5 H27 V26.5 H20 Z M16 7 L11 11.5 H21 Z"/>
        """);

    public static SvgImage Fide => Ozel(nameof(Fide), """
        <path class="Green" d="M15 21 C15 14 10 9.5 3 9.5 C3 16.5 8 21 15 21 Z"/>
        <path class="Green" d="M17 17 C17 10 21.5 5 29 5 C29 12 24.5 17 17 17 Z"/>
        <path class="Black" d="M15 14 H17 V27 H15 Z M7 27 H25 A1 1 0 0 1 25 29 H7 A1 1 0 0 1 7 27 Z"/>
        """);

    public static SvgImage Yaprak => Ozel(nameof(Yaprak), """
        <path class="Green" d="M28 4 C14 4 5 10 5 20 C5 23 6 25.5 7.5 27 L4 30.5 L5.5 32 L9 28.5 C10.5 29.5 12.5 30 14.5 30 C25 30 28 18 28 4 Z"/>
        <path class="White" d="M8.5 27 L22 11 L23.3 12.2 L9.8 28.2 Z"/>
        """);

    public static SvgImage Hasat => Ozel(nameof(Hasat), """
        <path class="Black" d="M8.5 14 C8.5 6 23.5 6 23.5 14 H21 C21 9 11 9 11 14 Z"/>
        <circle class="Red" cx="12" cy="13" r="4"/>
        <circle class="Green" cx="19.5" cy="12.5" r="3.5"/>
        <path class="Yellow" d="M3 15 H29 L26 29 H6 Z"/>
        <path class="White" d="M6.5 19 H25.5 V20.5 H6.5 Z M7.5 23.5 H24.5 V25 H7.5 Z"/>
        """);

    /// <summary>Sera Asistanı: yeşil konuşma balonu içinde yapay zekayı simgeleyen parıltı.</summary>
    public static SvgImage Asistan => Ozel(nameof(Asistan), """
        <path class="Green" d="M6 3 H26 A4 4 0 0 1 30 7 V20 A4 4 0 0 1 26 24 H13 L7 29.5 V24 H6 A4 4 0 0 1 2 20 V7 A4 4 0 0 1 6 3 Z"/>
        <path class="White" d="M14 6.5 L15.6 11.4 L20.5 13 L15.6 14.6 L14 19.5 L12.4 14.6 L7.5 13 L12.4 11.4 Z"/>
        <path class="White" d="M22.5 6 L23.3 8.2 L25.5 9 L23.3 9.8 L22.5 12 L21.7 9.8 L19.5 9 L21.7 8.2 Z"/>
        <path class="White" d="M22 15 L22.6 16.6 L24.2 17.2 L22.6 17.8 L22 19.4 L21.4 17.8 L19.8 17.2 L21.4 16.6 Z"/>
        """);

    /// <summary>Uygulama simgesi: yeşil zemin üzerinde beyaz fide.</summary>
    public static SvgImage Logo => Ozel(nameof(Logo), """
        <path class="Green" d="M7 1 H25 A6 6 0 0 1 31 7 V25 A6 6 0 0 1 25 31 H7 A6 6 0 0 1 1 25 V7 A6 6 0 0 1 7 1 Z"/>
        <path class="White" d="M15 20 C15 14.5 11 11 5.5 11 C5.5 16.5 9.5 20 15 20 Z"/>
        <path class="White" d="M17 16.5 C17 11 20.5 7 26.5 7 C26.5 12.5 23 16.5 17 16.5 Z"/>
        <path class="White" d="M15 14 H17 V25 H15 Z M9 24.5 H23 A1 1 0 0 1 23 26.5 H9 A1 1 0 0 1 9 24.5 Z"/>
        """);

    private static readonly Dictionary<(Color, Color), SvgPalette> Paletler = new();

    /// <summary>
    /// İkonun renkli parçalarının hepsini tek renge boyayan palet.
    /// İkondaki beyaz (oyuk) parçalar <paramref name="oyukRengi"/> ile boyanır; verilmezse beyaz kalır.
    /// </summary>
    public static SvgPalette TekRenkPalet(Color renk, Color? oyukRengi = null)
    {
        var anahtar = (renk, oyukRengi ?? Color.White);
        lock (Paletler)
        {
            if (Paletler.TryGetValue(anahtar, out var palet))
                return palet;

            palet = new SvgPalette();
            foreach (var ad in new[] { "Black", "Green", "Red", "Blue", "Yellow", "Purple", "Gray" })
                palet.Colors.Add(new SvgColor(ad, renk));
            palet.Colors.Add(new SvgColor("White", anahtar.Item2));
            Paletler[anahtar] = palet;
            return palet;
        }
    }

    /// <summary>SVG ikonu verilen palete göre, verilen boyutta (piksel) resme çevirir.</summary>
    public static Image Resim(SvgImage ikon, int boyut, SvgPalette palet) =>
        SvgBitmap.Create(ikon).Render(palet, boyut / ikon.Width, DefaultBoolean.Default, DefaultBoolean.Default);

    private static SvgImage Hazir(string anahtar)
    {
        lock (Onbellek)
        {
            if (!Onbellek.TryGetValue(anahtar, out var ikon))
            {
                ikon = ImageResourceCache.Default.GetSvgImage($"svgimages/{anahtar}.svg");
                Onbellek[anahtar] = ikon;
            }

            return ikon;
        }
    }

    private static SvgImage Ozel(string ad, string govde)
    {
        lock (Onbellek)
        {
            if (Onbellek.TryGetValue(ad, out var ikon))
                return ikon;

            string svg = $$"""
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32">
                <style type="text/css">.Black{fill:#727272;} .Green{fill:#039C23;} .Red{fill:#D11C1C;} .Yellow{fill:#FFB115;} .White{fill:#FFFFFF;}</style>
                {{govde}}
                </svg>
                """;
            using var akis = new System.IO.MemoryStream(Encoding.UTF8.GetBytes(svg));
            ikon = SvgImage.FromStream(akis);
            Onbellek[ad] = ikon;
            return ikon;
        }
    }
}
