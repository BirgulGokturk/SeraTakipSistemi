using System.Drawing.Drawing2D;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Kontroller;

internal enum BalonTuru
{
    Kullanici,
    Asistan,
    Bekliyor,
    Hata,
    Bilgi
}

/// <summary>
/// Sohbet mesajlarını alt alta balonlar halinde gösteren, kaydırılabilir alan.
/// Kullanıcı mesajları sağa (yeşil), asistan yanıtları sola (açık zemin) hizalanır.
/// </summary>
internal sealed class SohbetAkisi : XtraScrollableControl
{
    private readonly List<MesajBalonu> _balonlar = [];

    public SohbetAkisi()
    {
        Appearance.BackColor = YesilTema.Kart;
        Appearance.Options.UseBackColor = true;
        AlwaysScrollActiveControlIntoView = false;
        Padding = Bosluk(4, 8, 12, 8);
    }

    /// <summary>Balonlardaki bir bağlantıya (ör. "Ayarları aç") tıklandı; değer bağlantının adresidir.</summary>
    public event EventHandler<string>? BaglantiTiklandi;

    public int MesajSayisi => _balonlar.Count;

    public MesajBalonu Ekle(BalonTuru tur, string ust, string html, string? alt = null, string? kopyaMetni = null)
    {
        var balon = new MesajBalonu(tur, ust, html, alt, kopyaMetni);
        balon.BaglantiTiklandi += (_, adres) => BaglantiTiklandi?.Invoke(this, adres);
        _balonlar.Add(balon);
        Controls.Add(balon);
        Yerlestir();
        SonaKaydir();
        return balon;
    }

    public void Kaldir(MesajBalonu balon)
    {
        if (!_balonlar.Remove(balon))
            return;
        Controls.Remove(balon);
        balon.Dispose();
        Yerlestir();
    }

    public void Temizle()
    {
        foreach (var balon in _balonlar)
        {
            Controls.Remove(balon);
            balon.Dispose();
        }

        _balonlar.Clear();
        Yerlestir();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        bool sondaMi = VerticalScroll.Value + ClientSize.Height >= VerticalScroll.Maximum - Px(24);
        Yerlestir();
        if (sondaMi)
            SonaKaydir();
    }

    private void Yerlestir()
    {
        int genislik = ClientSize.Width - Padding.Horizontal;
        if (genislik <= 0)
            return;

        SuspendLayout();
        int y = Padding.Top + AutoScrollPosition.Y;
        foreach (var balon in _balonlar)
        {
            balon.Yerlestir(genislik);
            balon.Location = new Point(Padding.Left + AutoScrollPosition.X, y);
            y += balon.Height + Px(10);
        }

        ResumeLayout();
    }

    private void SonaKaydir()
    {
        if (_balonlar.Count == 0)
            return;
        PerformLayout();
        ScrollControlIntoView(_balonlar[^1]);
        // Uzun bir yanıtta balonun sonu görünsün diye en alta inilir.
        VerticalScroll.Value = Math.Max(VerticalScroll.Minimum, VerticalScroll.Maximum - VerticalScroll.LargeChange + 1);
        PerformLayout();
    }
}

/// <summary>Sohbetteki tek bir mesaj: üstte kim/saat satırı, altında yuvarlak köşeli balon içinde metin.</summary>
internal sealed class MesajBalonu : Control
{
    private static readonly Font UstFont = new("Segoe UI", 8.25f);
    private static readonly Font IcerikFont = new("Segoe UI", 10f);

    private readonly BalonTuru _tur;
    private readonly LabelControl _ust;
    private readonly LabelControl _icerik;
    private readonly LabelControl? _alt;
    private readonly string? _kopyaMetni;
    private readonly System.Windows.Forms.Timer? _noktaZamanlayici;
    private Rectangle _balon;
    private int _nokta;

    public MesajBalonu(BalonTuru tur, string ust, string html, string? alt, string? kopyaMetni)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        _tur = tur;
        _kopyaMetni = kopyaMetni;
        BackColor = YesilTema.Kart;

        _ust = Etiket(UstFont, YesilTema.SolukYazi, YesilTema.Kart);
        _ust.Text = kopyaMetni is null ? ust : $"{ust}  ·  <href=kopyala>Kopyala</href>";
        _ust.HyperlinkClick += (_, e) => BaglantiyaGit(e.Link);

        _icerik = Etiket(IcerikFont, YaziRengi, ZeminRengi);
        _icerik.Text = html;
        _icerik.HyperlinkClick += (_, e) => BaglantiyaGit(e.Link);

        Controls.Add(_ust);
        Controls.Add(_icerik);

        if (alt is not null)
        {
            _alt = Etiket(UstFont, YesilTema.SolukYazi, YesilTema.Kart);
            _alt.Text = alt;
            Controls.Add(_alt);
        }

        if (tur == BalonTuru.Bekliyor)
        {
            // "Yanıt hazırlanıyor..." yazısının sonundaki noktalar canlandırılır.
            _noktaZamanlayici = new System.Windows.Forms.Timer { Interval = 450 };
            _noktaZamanlayici.Tick += (_, _) =>
            {
                _nokta = (_nokta + 1) % 4;
                _icerik.Text = html + new string('.', _nokta) + "<color=" + ZeminHtml + ">" + new string('.', 3 - _nokta) + "</color>";
            };
            _noktaZamanlayici.Start();
        }
    }

    public event EventHandler<string>? BaglantiTiklandi;

    private bool SagdaMi => _tur == BalonTuru.Kullanici;

    private Color ZeminRengi => _tur switch
    {
        BalonTuru.Kullanici => YesilTema.Ana,
        BalonTuru.Hata => YesilTema.KritikZemin,
        BalonTuru.Bilgi => YesilTema.PasifZemin,
        _ => YesilTema.Renk("#F1F6F1")
    };

    private string ZeminHtml => $"#{ZeminRengi.R:X2}{ZeminRengi.G:X2}{ZeminRengi.B:X2}";

    private Color YaziRengi => _tur switch
    {
        BalonTuru.Kullanici => Color.White,
        BalonTuru.Hata => YesilTema.Kritik,
        BalonTuru.Bekliyor or BalonTuru.Bilgi => YesilTema.SolukYazi,
        _ => YesilTema.Yazi
    };

    private Color KenarRengi => _tur switch
    {
        BalonTuru.Kullanici => YesilTema.Ana,
        BalonTuru.Hata => YesilTema.Renk("#F3C5C0"),
        _ => YesilTema.Renk("#DDE8DD")
    };

    /// <summary>Verilen genişliğe göre balonu yerleştirir ve kendi yüksekliğini hesaplar.</summary>
    public void Yerlestir(int genislik)
    {
        int ic = Px(14);
        int ustYukseklik = Px(20);
        int azami = SagdaMi ? (int)(genislik * 0.72) : Math.Min((int)(genislik * 0.9), Px(860));
        azami = Math.Max(azami, Px(160));

        int metinGenisligi = azami - 2 * ic;
        if (SagdaMi || _tur is BalonTuru.Bekliyor or BalonTuru.Bilgi)
        {
            // Kısa mesajlarda balon metin kadar daralır.
            var olcu = TextRenderer.MeasureText(_icerik.Text.Replace("<br>", "\n"), IcerikFont,
                new Size(metinGenisligi, int.MaxValue), TextFormatFlags.WordBreak);
            metinGenisligi = Math.Min(metinGenisligi, olcu.Width + Px(8));
        }

        _icerik.Width = metinGenisligi;
        int metinYuksekligi = _icerik.Height;

        int balonGenisligi = metinGenisligi + 2 * ic;
        int x = SagdaMi ? genislik - balonGenisligi : 0;
        _balon = new Rectangle(x, ustYukseklik, balonGenisligi, metinYuksekligi + 2 * Px(10));

        _ust.Width = Math.Max(balonGenisligi, Px(260));
        _ust.Location = new Point(SagdaMi ? genislik - _ust.Width : x + Px(2), 0);
        _ust.Appearance.TextOptions.HAlignment = SagdaMi ? HorzAlignment.Far : HorzAlignment.Near;
        _icerik.Location = new Point(x + ic, ustYukseklik + Px(10));

        int yukseklik = _balon.Bottom + 1;
        if (_alt is not null)
        {
            _alt.Width = balonGenisligi;
            _alt.Location = new Point(x + Px(2), _balon.Bottom + Px(4));
            yukseklik = _alt.Bottom;
        }

        Size = new Size(genislik, yukseklik);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var yol = KartPanel.YuvarlakYol(_balon, Px(12));
        using var firca = new SolidBrush(ZeminRengi);
        using var kalem = new Pen(KenarRengi);
        e.Graphics.FillPath(firca, yol);
        e.Graphics.DrawPath(kalem, yol);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _noktaZamanlayici?.Dispose();
        base.Dispose(disposing);
    }

    private void BaglantiyaGit(string? adres)
    {
        if (string.IsNullOrEmpty(adres))
            return;

        if (adres == "kopyala")
        {
            Clipboard.SetText(_kopyaMetni ?? string.Empty);
            _ust.Text = _ust.Text.Replace("<href=kopyala>Kopyala</href>", "<color=#2E7D32>Kopyalandı ✓</color>");
            return;
        }

        BaglantiTiklandi?.Invoke(this, adres);
    }

    private static LabelControl Etiket(Font font, Color yazi, Color zemin)
    {
        var etiket = new LabelControl
        {
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Cursor = Cursors.Default
        };
        etiket.Appearance.Font = font;
        etiket.Appearance.ForeColor = yazi;
        etiket.Appearance.BackColor = zemin;
        etiket.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Appearance.Options.UseBackColor = true;
        return etiket;
    }
}
