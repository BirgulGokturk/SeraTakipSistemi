using System.Globalization;
using System.Runtime.InteropServices;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using SeraTakip.Business.Models;
using SeraTakip.Business.Services;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Forms;

/// <summary>
/// Açılış (karşılama) ekranı: uygulamanın adı, günün kısa özeti ve "Uygulamaya giriş" düğmesi.
/// Veritabanı bu ekran açıkken arka planda hazırlanır; hazır olunca giriş düğmesi etkinleşir.
/// Ana pencere ekrana gelince bu ekran kendiliğinden kapanır.
/// </summary>
internal sealed class KarsilamaFormu : XtraForm
{
    private const int Genislik = 860;
    private const int Yukseklik = 500;
    private const int SolGenislik = 330;

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly Panel _sag;
    private readonly MarqueeProgressBarControl _ilerleme;
    private readonly LabelControl _durum;
    private readonly SimpleButton _btnGiris;
    private readonly SimpleButton _btnCikis;

    public KarsilamaFormu()
    {
        Text = "Sera Ekim ve Bakım Takip Sistemi";
        IconOptions.SvgImage = Ikonlar.Logo;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(Px(Genislik), Px(Yukseklik));
        KeyPreview = true;

        // 1 piksellik ince çerçeve: form zemini çizgi renginde, içerik 1 piksel içeride.
        Appearance.BackColor = YesilTema.Cizgi;
        Appearance.Options.UseBackColor = true;
        Padding = new Padding(1);

        var sol = SolPaneliOlustur();
        _sag = new Panel { Dock = DockStyle.Fill, BackColor = YesilTema.Kart };

        Etiket(_sag, "Hoş geldiniz", 40, 40, 440, new Font("Segoe UI Semibold", 20f), YesilTema.Koyu);
        Etiket(_sag, DateTime.Today.ToString("d MMMM yyyy, dddd", Turkce), 42, 86, 440, new Font("Segoe UI", 10.5f), YesilTema.SolukYazi);
        Etiket(_sag, "BUGÜN SERALARINIZDA", 42, 138, 440, new Font("Segoe UI Semibold", 8.25f), YesilTema.SolukYazi);

        _ilerleme = new MarqueeProgressBarControl { Bounds = Alan(42, 168, 300, 6) };
        _ilerleme.Properties.ShowTitle = false;
        _sag.Controls.Add(_ilerleme);
        _durum = Etiket(_sag, "Veritabanı hazırlanıyor…", 42, 182, 440, new Font("Segoe UI", 9.75f), YesilTema.SolukYazi);

        _btnGiris = Dugmeler.Olustur("Uygulamaya giriş", null, "Ana ekranı aç (Enter)", birincil: true);
        _btnGiris.Bounds = Alan(40, 352, 200, 40);
        _btnGiris.Enabled = false;
        _btnGiris.Click += (_, _) => Gir();
        _btnCikis = Dugmeler.Olustur("Çıkış", null, "Uygulamayı kapat (Esc)");
        _btnCikis.Bounds = Alan(252, 352, 100, 40);
        _btnCikis.Click += (_, _) => Close();
        _sag.Controls.Add(_btnGiris);
        _sag.Controls.Add(_btnCikis);

        // Alt bilgi: hazırlayan ve ders
        var cizgi = new Panel { Bounds = Alan(40, 418, Genislik - SolGenislik - 80, 1), BackColor = YesilTema.Cizgi };
        _sag.Controls.Add(cizgi);
        Etiket(_sag, "Hazırlayan: 250541094 Birgül GÖKTÜRK", 40, 430, 460, new Font("Segoe UI Semibold", 8.75f), YesilTema.Yazi);
        Etiket(_sag, "Fırat Üniversitesi Teknoloji Fakültesi · Yazılım Mühendisliği\nYMH219 Nesne Tabanlı Programlama dönem projesi",
            40, 450, 460, new Font("Segoe UI", 8.25f), YesilTema.SolukYazi);

        Controls.Add(_sag);
        Controls.Add(sol);
    }

    /// <summary>Ana pencere oluşturulduğunda (giriş seçildiğinde) bildirilir; uygulama artık o pencereyle sürer.</summary>
    public event EventHandler<Form>? AnaPencereAcildi;

    protected override CreateParams CreateParams
    {
        get
        {
            // Kenarlıksız pencerenin çevresinde hafif bir gölge olsun.
            const int CS_DROPSHADOW = 0x20000;
            var cp = base.CreateParams;
            cp.ClassStyle |= CS_DROPSHADOW;
            return cp;
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // Windows 11'de köşeler yuvarlatılır (eski sürümlerde bu çağrı etkisizdir).
        int tercih = 2; // DWMWCP_ROUND
        _ = DwmSetWindowAttribute(Handle, 33, ref tercih, sizeof(int));
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);

        try
        {
            // Veritabanı oluşturma/güncelleme ve özet sorgusu arka planda yapılır; ekran donmaz.
            var ozet = await Task.Run(() =>
            {
                VeritabaniServisi.Hazirla();
                return new GostergePaneliServisi().OzetGetir();
            });
            if (IsDisposed)
                return;

            _ilerleme.Visible = false;
            _durum.Visible = false;
            OzetiGoster(ozet);
            _btnGiris.Enabled = true;
            _btnGiris.Focus();
        }
        catch (Exception ex)
        {
            if (IsDisposed)
                return;

            _ilerleme.Visible = false;
            _durum.Appearance.ForeColor = YesilTema.Kritik;
            _durum.Text = $"Veritabanı hazırlanamadı: {ex.Message}";
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Enter when _btnGiris.Enabled:
                Gir();
                return true;
            case Keys.Escape:
                Close();
                return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Gir()
    {
        if (!_btnGiris.Enabled)
            return;

        _btnGiris.Enabled = false;
        _btnCikis.Enabled = false;
        _btnGiris.Text = "Açılıyor…";
        UseWaitCursor = true;
        Update();

        // Ana pencere hazırlanırken bu ekran açık kalır; ana pencere görününce kapanır.
        var ana = new AnaForm();
        AnaPencereAcildi?.Invoke(this, ana);
        ana.Shown += (_, _) => Close();
        ana.Show();
    }

    // ------------------------------------------------------------------ Bölümler

    private Panel SolPaneliOlustur()
    {
        var sol = new Panel { Dock = DockStyle.Left, Width = Px(SolGenislik), BackColor = YesilTema.Koyu };

        var logo = new PictureBox
        {
            Bounds = Alan(36, 44, 72, 72),
            BackColor = YesilTema.Koyu,
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = Ikonlar.Resim(Ikonlar.Logo, Px(72), Ikonlar.TekRenkPalet(YesilTema.Orta))
        };
        sol.Controls.Add(logo);

        Etiket(sol, "Sera Ekim ve Bakım Takip Sistemi", 36, 138, 260, new Font("Segoe UI Semibold", 18f), Color.White);
        Etiket(sol, "Seralardaki ekimleri, bakım işlerini, sıcaklık ve nem ölçümlerini, hasatları ve malzeme stoklarını tek yerden takip edin.",
            36, 232, 260, new Font("Segoe UI", 9.75f), YesilTema.Acik);
        Etiket(sol, "Sürüm 1.0.0", 36, Yukseklik - 50, 260, new Font("Segoe UI", 8.25f), YesilTema.Acik);

        // Kenarlıksız pencere sol panelden tutulup taşınabilsin.
        sol.MouseDown += PencereyiTasi;
        foreach (Control c in sol.Controls)
            c.MouseDown += PencereyiTasi;
        return sol;
    }

    private void OzetiGoster(GostergeOzeti o)
    {
        (SvgImage Ikon, string Metin, Color Renk)[] satirlar =
        [
            (Ikonlar.Fide, $"{o.AktifEkimSayisi} devam eden ekim · {o.ToplamFideSayisi:#,##0} fide · {o.AktifSeraSayisi} sera", YesilTema.Ana),
            (Ikonlar.BakimPlani,
                o.GecikenBakimSayisi > 0
                    ? $"Bugün {o.BugunkuBakimSayisi} bakım planlı, {o.GecikenBakimSayisi} bakım gecikmiş"
                    : $"Bugün {o.BugunkuBakimSayisi} bakım planlı, geciken iş yok",
                o.GecikenBakimSayisi > 0 ? YesilTema.Kritik : YesilTema.Bilgi),
            (Ikonlar.Malzeme,
                o.KritikStokSayisi > 0 ? $"{o.KritikStokSayisi} malzemenin stoğu kritik seviyede" : "Malzeme stokları yeterli",
                o.KritikStokSayisi > 0 ? YesilTema.Uyari : YesilTema.Basarili),
            (Ikonlar.Hasat,
                o.YaklasanHasatSayisi > 0 ? $"{o.YaklasanHasatSayisi} ekimin hasadı yaklaşıyor" : "Yaklaşan hasat yok",
                YesilTema.Ana)
        ];

        for (int i = 0; i < satirlar.Length; i++)
        {
            var (ikon, metin, renk) = satirlar[i];
            int y = 162 + i * 36;
            _sag.Controls.Add(new PictureBox
            {
                Bounds = Alan(42, y + 2, 20, 20),
                BackColor = YesilTema.Kart,
                Image = Ikonlar.Resim(ikon, Px(20), Ikonlar.TekRenkPalet(renk))
            });
            Etiket(_sag, metin, 72, y + 2, 420, new Font("Segoe UI", 10f), YesilTema.Yazi);
        }
    }

    // ------------------------------------------------------------------ Yardımcılar

    private static Rectangle Alan(int x, int y, int genislik, int yukseklik) =>
        new(Px(x), Px(y), Px(genislik), Px(yukseklik));

    /// <summary>Verilen genişlikte, gerekirse alt satıra kayan sabit yazı tipli etiket ekler.</summary>
    private static LabelControl Etiket(Control ebeveyn, string metin, int x, int y, int genislik, Font font, Color renk)
    {
        var etiket = new LabelControl
        {
            Text = metin,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Location = new Point(Px(x), Px(y)),
            Width = Px(genislik),
            BackColor = Color.Transparent
        };
        etiket.Appearance.Font = font;
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        ebeveyn.Controls.Add(etiket);
        return etiket;
    }

    private void PencereyiTasi(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
            return;

        const int WM_NCLBUTTONDOWN = 0xA1;
        const int HTCAPTION = 0x2;
        ReleaseCapture();
        SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
