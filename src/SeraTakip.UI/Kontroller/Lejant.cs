using System.Drawing.Drawing2D;
using System.Drawing.Text;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Kontroller;

/// <summary>Lejanttaki bir satır: renk işareti, açıklama ve sağda isteğe bağlı bir değer (ör. adet).</summary>
internal sealed record LejantOgesi(Color Renk, string Metin, string? Deger = null);

/// <summary>
/// Renk işaretli kısa bir liste çizer (takvimdeki bakım türleri, grafik serileri vb.).
/// Yüksekliği satır sayısına göre kendiliğinden ayarlanır.
/// </summary>
internal sealed class Lejant : Control
{
    private static readonly Font BaslikFontu = new("Segoe UI Semibold", 9.25f);
    private static readonly Font MetinFontu = new("Segoe UI", 9.25f);

    private IReadOnlyList<LejantOgesi> _ogeler = [];

    public Lejant(string baslik, bool seritli = false)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        Baslik = baslik;
        Seritli = seritli;
        BackColor = YesilTema.Kart;
        Dock = DockStyle.Top;
        Height = SatirYuksekligi;
    }

    public string Baslik { get; }

    /// <summary>true ise renk işareti daire yerine dikey şerit olarak çizilir (takvimdeki durum şeridi gibi).</summary>
    public bool Seritli { get; }

    private static int SatirYuksekligi => Px(28);

    public void Doldur(IEnumerable<LejantOgesi> ogeler)
    {
        _ogeler = ogeler.ToList();
        Height = SatirYuksekligi * (_ogeler.Count + 1) + Px(8);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        int y = 0;
        TextRenderer.DrawText(g, Baslik, BaslikFontu, new Rectangle(0, y, Width, SatirYuksekligi), YesilTema.Koyu,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        y += SatirYuksekligi;

        if (_ogeler.Count == 0)
        {
            TextRenderer.DrawText(g, "Kayıt yok", MetinFontu, new Rectangle(0, y, Width, SatirYuksekligi), YesilTema.SolukYazi,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            return;
        }

        foreach (var oge in _ogeler)
        {
            var satir = new Rectangle(0, y, Width, SatirYuksekligi);
            using (var firca = new SolidBrush(oge.Renk))
            {
                if (Seritli)
                    g.FillRectangle(firca, new Rectangle(Px(2), satir.Y + Px(6), Px(5), satir.Height - Px(12)));
                else
                    g.FillEllipse(firca, new Rectangle(Px(2), satir.Y + (satir.Height - Px(10)) / 2, Px(10), Px(10)));
            }

            int degerGenisligi = oge.Deger is null ? 0 : Px(48);
            TextRenderer.DrawText(g, oge.Metin, MetinFontu,
                Rectangle.FromLTRB(Px(20), satir.Top, satir.Right - degerGenisligi, satir.Bottom), YesilTema.Yazi,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (oge.Deger is not null)
            {
                TextRenderer.DrawText(g, oge.Deger, MetinFontu,
                    Rectangle.FromLTRB(satir.Right - degerGenisligi, satir.Top, satir.Right - Px(2), satir.Bottom), YesilTema.SolukYazi,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            y += SatirYuksekligi;
        }
    }
}
