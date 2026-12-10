using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Kontroller;

/// <summary>Uygulamadaki düğmelerin ortak görünümü.</summary>
internal static class Dugmeler
{
    private static readonly Font BirincilFont = new("Segoe UI Semibold", 9.75f);

    /// <summary>İkonlu düğme. Birincil düğme (ör. Kaydet) yeşil zeminle öne çıkar.</summary>
    public static SimpleButton Olustur(string metin, SvgImage? ikon, string? ipucu = null, bool birincil = false)
    {
        var dugme = new SimpleButton
        {
            Text = metin,
            Height = Px(36),
            Margin = Bosluk(0, 0, 8, 0),
            Cursor = Cursors.Hand
        };

        if (ipucu is not null)
            dugme.ToolTip = ipucu;

        if (ikon is not null)
        {
            dugme.ImageOptions.SvgImage = ikon;
            dugme.ImageOptions.SvgImageSize = new Size(Px(16), Px(16));
        }

        if (birincil)
        {
            dugme.Appearance.BackColor = DXSkinColors.FillColors.Primary;
            dugme.Appearance.ForeColor = Color.White;
            dugme.Appearance.Font = BirincilFont;
            dugme.Appearance.Options.UseBackColor = true;
            dugme.Appearance.Options.UseForeColor = true;
            dugme.Appearance.Options.UseFont = true;
            dugme.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.Full;
        }

        dugme.Width = TextRenderer.MeasureText(metin, birincil ? BirincilFont : dugme.Font).Width + Px(ikon is null ? 32 : 54);
        return dugme;
    }

    /// <summary>Hızlı filtre düğmesi: aynı gruptan yalnızca biri seçili olabilir.</summary>
    public static CheckButton Filtre(string metin)
    {
        var dugme = new CheckButton
        {
            Text = metin,
            GroupIndex = 1,
            Height = Px(30),
            Margin = Bosluk(0, 0, 6, 0),
            Cursor = Cursors.Hand
        };
        MetniAyarla(dugme, metin);
        return dugme;
    }

    public static void MetniAyarla(SimpleButton dugme, string metin)
    {
        dugme.Text = metin;
        dugme.Width = TextRenderer.MeasureText(metin, dugme.Font).Width + Px(28);
    }
}
