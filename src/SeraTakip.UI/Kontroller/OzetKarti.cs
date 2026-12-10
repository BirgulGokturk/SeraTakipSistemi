using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Svg;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Kontroller;

/// <summary>
/// Gösterge panelindeki tıklanabilir özet kutucuğu: başlık, büyük bir sayı ve kısa bir açıklama.
/// Tıklanınca ilgili ekran açılır.
/// </summary>
internal sealed class OzetKarti : Control
{
    private static readonly Font BaslikFontu = new("Segoe UI Semibold", 9.75f);
    private static readonly Font DegerFontu = new("Segoe UI Semibold", 20f);
    private static readonly Font AltMetinFontu = new("Segoe UI", 9f);

    private bool _uzerinde;
    private string _deger = "–";
    private string _altMetin = string.Empty;
    private Color _vurgu = YesilTema.Ana;
    private Color _altMetinRengi = YesilTema.SolukYazi;

    public OzetKarti(string baslik, SvgImage ikon)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        Baslik = baslik;
        Ikon = ikon;
        BackColor = YesilTema.Zemin;
        Cursor = Cursors.Hand;
        Margin = Bosluk(0, 0, 12, 0);
        MinimumSize = new Size(Px(170), Px(110));
    }

    public string Baslik { get; }

    public SvgImage Ikon { get; }

    public void Guncelle(string deger, string altMetin, Color vurgu, Color? altMetinRengi = null)
    {
        _deger = deger;
        _altMetin = altMetin;
        _vurgu = vurgu;
        _altMetinRengi = altMetinRengi ?? YesilTema.SolukYazi;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _uzerinde = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _uzerinde = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        // Kart zemini ve kenarlık (üzerine gelince vurgu renginde)
        var kart = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var yol = KartPanel.YuvarlakYol(kart, Px(10)))
        using (var firca = new SolidBrush(YesilTema.Kart))
        using (var kalem = new Pen(_uzerinde ? _vurgu : YesilTema.Cizgi, _uzerinde ? 1.5f : 1f))
        {
            g.FillPath(firca, yol);
            g.DrawPath(kalem, yol);
        }

        // Soldaki renkli şerit
        using (var serit = KartPanel.YuvarlakYol(new Rectangle(0, Px(16), Px(4), Height - Px(32)), Px(2)))
        using (var firca = new SolidBrush(_vurgu))
            g.FillPath(firca, serit);

        // Sol üstte, vurgu renginin açık tonunda daire içinde ikon; başlık hemen yanında
        int sol = Px(18);
        int kutu = Px(32);
        var ikonAlani = new Rectangle(sol, Px(12), kutu, kutu);
        using (var firca = new SolidBrush(Color.FromArgb(32, _vurgu)))
            g.FillEllipse(firca, ikonAlani);
        using (var cache = new GraphicsCache(g))
            cache.DrawSvgImage(Ikon, Rectangle.Inflate(ikonAlani, -Px(7), -Px(7)), Ikonlar.TekRenkPalet(_vurgu));

        int baslikSolu = ikonAlani.Right + Px(10);
        TextRenderer.DrawText(g, Baslik, BaslikFontu, new Rectangle(baslikSolu, ikonAlani.Top, Width - baslikSolu - Px(10), kutu), YesilTema.SolukYazi,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, _deger, DegerFontu, new Rectangle(sol - Px(2), Px(46), Width - sol - Px(10), Px(38)), YesilTema.Yazi,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, _altMetin, AltMetinFontu, new Rectangle(sol, Height - Px(30), Width - sol - Px(12), Px(22)), _altMetinRengi,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
