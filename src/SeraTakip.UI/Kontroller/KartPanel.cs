using System.ComponentModel;
using System.Drawing.Drawing2D;
using DevExpress.XtraEditors;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Kontroller;

/// <summary>
/// Beyaz zeminli, köşeleri yuvarlatılmış içerik kartı.
/// Ekrandaki her bölüm (liste, form, grafik...) ayrı bir kartta durur; böylece alanlar net biçimde ayrılır.
/// </summary>
internal class KartPanel : Panel
{
    private readonly LabelControl? _baslik;
    private readonly LabelControl? _aciklama;

    public KartPanel(string? baslik = null, string? aciklama = null)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        BackColor = YesilTema.Zemin;
        Padding = Bosluk(16, 12, 16, 14);

        Icerik = new Panel { Dock = DockStyle.Fill, BackColor = YesilTema.Kart };
        Controls.Add(Icerik);

        if (baslik is null)
            return;

        BaslikAlani = new Panel { Dock = DockStyle.Top, Height = Px(aciklama is null ? 36 : 52), BackColor = YesilTema.Kart };
        SagAlan = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = YesilTema.Kart,
            Padding = new Padding(0)
        };

        _baslik = new LabelControl { Text = baslik, Location = new Point(0, 0) };
        _baslik.Appearance.Font = new Font("Segoe UI Semibold", 11.25f);
        _baslik.Appearance.ForeColor = YesilTema.Yazi;

        BaslikAlani.Controls.Add(_baslik);
        if (aciklama is not null)
        {
            _aciklama = new LabelControl { Text = aciklama, Location = new Point(0, Px(26)) };
            _aciklama.Appearance.ForeColor = YesilTema.SolukYazi;
            BaslikAlani.Controls.Add(_aciklama);
        }

        BaslikAlani.Controls.Add(SagAlan);
        Controls.Add(BaslikAlani);
    }

    /// <summary>Kartın asıl içeriğinin ekleneceği alan.</summary>
    public Panel Icerik { get; }

    /// <summary>Başlığın sağındaki düğmeler vb. için alan (başlık yoksa null).</summary>
    public FlowLayoutPanel? SagAlan { get; }

    public Panel? BaslikAlani { get; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Baslik
    {
        get => _baslik?.Text ?? string.Empty;
        set
        {
            if (_baslik is not null)
                _baslik.Text = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Aciklama
    {
        get => _aciklama?.Text ?? string.Empty;
        set
        {
            if (_aciklama is not null)
                _aciklama.Text = value;
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color AciklamaRengi
    {
        set
        {
            if (_aciklama is not null)
                _aciklama.Appearance.ForeColor = value;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var yol = YuvarlakYol(new Rectangle(0, 0, Width - 1, Height - 1), Px(10));
        using var firca = new SolidBrush(YesilTema.Kart);
        using var kalem = new Pen(YesilTema.Cizgi);
        g.FillPath(firca, yol);
        g.DrawPath(kalem, yol);
    }

    public static GraphicsPath YuvarlakYol(Rectangle r, int yaricap)
    {
        int cap = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
