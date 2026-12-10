using System.ComponentModel.DataAnnotations;
using System.Reflection;
using DevExpress.Utils.Drawing;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Kontroller;

/// <summary>
/// Bir kaydın ekranda hangi renkle vurgulanacağı.
/// </summary>
internal enum Durum
{
    Normal,
    Basarili,
    Bilgi,
    Uyari,
    Kritik,
    Pasif
}

/// <summary>Tablodaki "Durum" sütununda gösterilen renkli etiket.</summary>
internal readonly record struct Rozet(string Metin, Durum Durum);

internal static class DurumCizimi
{
    public static (Color Yazi, Color Zemin) Renkler(Durum durum) => durum switch
    {
        Durum.Basarili => (YesilTema.Basarili, YesilTema.BasariliZemin),
        Durum.Bilgi => (YesilTema.Bilgi, YesilTema.BilgiZemin),
        Durum.Uyari => (YesilTema.Uyari, YesilTema.UyariZemin),
        Durum.Kritik => (YesilTema.Kritik, YesilTema.KritikZemin),
        Durum.Pasif => (YesilTema.Pasif, YesilTema.PasifZemin),
        _ => (YesilTema.Yazi, YesilTema.CokAcik)
    };

    /// <summary>Hücrenin içine, sola yaslı, hap biçiminde bir etiket çizer.</summary>
    public static void RozetCiz(GraphicsCache cache, Rectangle hucre, Rozet rozet, Font font)
    {
        if (string.IsNullOrEmpty(rozet.Metin))
            return;

        var (yazi, zemin) = Renkler(rozet.Durum);
        using var kalinFont = new Font(font.FontFamily, font.Size - 0.75f, FontStyle.Bold);
        var olcu = TextRenderer.MeasureText(rozet.Metin, kalinFont);
        int yukseklik = Math.Min(hucre.Height - Px(8), olcu.Height + Px(6));
        int genislik = Math.Min(hucre.Width - Px(8), olcu.Width + Px(14));
        var hap = new Rectangle(hucre.X + Px(6), hucre.Y + (hucre.Height - yukseklik) / 2, genislik, yukseklik);

        cache.FillRoundedRectangle(zemin, hap, new CornerRadius(yukseklik / 2));
        TextRenderer.DrawText(cache.Graphics, rozet.Metin, kalinFont, hap, yazi,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }

    /// <summary>Hücrenin solunda küçük renkli bir daire, yanında metin çizer (ör. bakım türünün rengi).</summary>
    public static void NoktaliMetinCiz(GraphicsCache cache, Rectangle hucre, string metin, Color nokta, Color yazi, Font font)
    {
        if (yazi.IsEmpty || yazi.A == 0)
            yazi = YesilTema.Yazi;

        int cap = Px(10);
        var daire = new Rectangle(hucre.X + Px(6), hucre.Y + (hucre.Height - cap) / 2, cap, cap);
        cache.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var firca = new SolidBrush(nokta))
            cache.Graphics.FillEllipse(firca, daire);

        var metinAlani = Rectangle.FromLTRB(daire.Right + Px(8), hucre.Y, hucre.Right - Px(2), hucre.Bottom);
        using var bicim = new StringFormat(StringFormatFlags.NoWrap)
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter
        };
        cache.DrawString(metin, font, cache.GetSolidBrush(yazi), metinAlani, bicim);
    }
}

internal static class EnumMetni
{
    /// <summary>Enum değerinin [Display(Name)] ile verilen Türkçe adını döndürür.</summary>
    public static string Al(Enum deger)
    {
        var alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
    }
}
