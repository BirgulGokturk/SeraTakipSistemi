using DevExpress.Utils.Svg;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using SeraTakip.Business.Services;
using SeraTakip.UI.Moduller;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Forms;

/// <summary>
/// Ana pencere: solda koyu yeşil menü, sağda seçilen ekran, altta durum çubuğu.
/// Ekranlar ilk açıldıklarında oluşturulur ve sonra saklanır; başka bir ekranda veri değişirse
/// bir sonraki gösterimde yenilenir.
/// </summary>
public partial class AnaForm : FluentDesignForm
{
    private const string UygulamaAdi = "Sera Ekim ve Bakım Takip Sistemi";

    private readonly Dictionary<AccordionControlElement, ModulAnahtari> _menuModulleri;
    private readonly Dictionary<ModulAnahtari, ModulKontrolu> _moduller = [];
    private readonly Panel _modulAlani;
    private readonly LabelControl _bildirimEtiketi;
    private readonly System.Windows.Forms.Timer _bildirimZamanlayici = new() { Interval = 5000 };

    private ModulKontrolu? _aktifModul;
    private AccordionControlElement? _aktifMenuOgesi;

    public AnaForm()
    {
        InitializeComponent();

        _menuModulleri = new()
        {
            [aceGostergePaneli] = ModulAnahtari.GostergePaneli,
            [aceRaporlar] = ModulAnahtari.Raporlar,
            [aceSeraAsistani] = ModulAnahtari.SeraAsistani,
            [aceSeralar] = ModulAnahtari.Seralar,
            [aceEkimler] = ModulAnahtari.Ekimler,
            [aceHasatlar] = ModulAnahtari.Hasatlar,
            [aceBakimPlani] = ModulAnahtari.BakimPlani,
            [aceBakimTakvimi] = ModulAnahtari.BakimTakvimi,
            [aceOrtamOlcumleri] = ModulAnahtari.OrtamOlcumleri,
            [aceBitkiTurleri] = ModulAnahtari.BitkiTurleri,
            [aceBakimTurleri] = ModulAnahtari.BakimTurleri,
            [acePersonel] = ModulAnahtari.Personel,
            [aceMalzemeler] = ModulAnahtari.Malzemeler
        };

        components!.Add(_bildirimZamanlayici);
        IconOptions.SvgImage = Ikonlar.Logo;
        MenuyuHazirla();
        (_modulAlani, _bildirimEtiketi) = IcerikAlaniniHazirla();
        _bildirimZamanlayici.Tick += (_, _) =>
        {
            _bildirimZamanlayici.Stop();
            _bildirimEtiketi.Visible = false;
        };
        WindowState = FormWindowState.Maximized;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ModulGoster(ModulAnahtari.GostergePaneli);
    }

    // ------------------------------------------------------------------ Menü

    private void MenuyuHazirla()
    {
        menu.OptionsHamburgerMenu.DisplayMode = AccordionControlDisplayMode.Inline;
        menu.OptionsMinimizing.NormalWidth = Px(250);
        menu.Width = Px(250);

        // Koyu yeşil menü, beyaz yazılar; seçili öğe daha açık bir yeşille vurgulanır.
        var gorunum = menu.Appearance;
        gorunum.AccordionControl.BackColor = YesilTema.Koyu;
        gorunum.AccordionControl.Options.UseBackColor = true;

        gorunum.Group.Normal.ForeColor = YesilTema.Acik;
        gorunum.Group.Normal.Font = new Font("Segoe UI Semibold", 9f);
        gorunum.Group.Hovered.ForeColor = Color.White;
        gorunum.Group.Hovered.BackColor = YesilTema.Renk("#256B2A");
        gorunum.Group.Pressed.ForeColor = Color.White;

        gorunum.Item.Normal.ForeColor = Color.White;
        gorunum.Item.Normal.Font = new Font("Segoe UI", 10f);
        gorunum.Item.Hovered.ForeColor = Color.White;
        gorunum.Item.Hovered.BackColor = YesilTema.Renk("#2B732F");
        gorunum.Item.Pressed.ForeColor = Color.White;
        gorunum.Item.Pressed.BackColor = YesilTema.Renk("#3B8C40");
        // Seçili öğe yalnızca zemin rengiyle ayrılır; yazı tipi değişmez ki menü yazıları büyüyüp küçülmesin.
        gorunum.Item.Pressed.Font = gorunum.Item.Normal.Font;

        MenuIkonu(aceGostergePaneli, Ikonlar.GostergePaneli);
        MenuIkonu(aceRaporlar, Ikonlar.Rapor);
        MenuIkonu(aceSeraAsistani, Ikonlar.Asistan);
        MenuIkonu(aceSeralar, Ikonlar.Sera);
        MenuIkonu(aceEkimler, Ikonlar.Fide);
        MenuIkonu(aceHasatlar, Ikonlar.Hasat);
        MenuIkonu(aceBakimPlani, Ikonlar.BakimPlani);
        MenuIkonu(aceBakimTakvimi, Ikonlar.Takvim);
        MenuIkonu(aceOrtamOlcumleri, Ikonlar.OrtamOlcumu);
        MenuIkonu(aceBitkiTurleri, Ikonlar.Yaprak);
        MenuIkonu(aceBakimTurleri, Ikonlar.BakimTuru);
        MenuIkonu(acePersonel, Ikonlar.Personel);
        MenuIkonu(aceMalzemeler, Ikonlar.Malzeme);

        aceGostergePaneli.Hint = "Günün özeti ve bekleyen işler";
        aceBakimPlani.Hint = "Planlanan, yapılan ve geciken bakımlar";
        aceBakimTakvimi.Hint = "Bakımları ay ya da hafta görünümünde görün, sürükleyerek taşıyın";
        aceRaporlar.Hint = "Grafikler, yazdırılabilir raporlar ve PDF";
        aceSeraAsistani.Hint = "Yapay zekaya seralarınızla ilgili soru sorun, günün özetini alın";
    }

    /// <summary>Menü ikonları koyu zemin üzerinde okunsun diye beyaza boyanır.</summary>
    private static void MenuIkonu(AccordionControlElement oge, SvgImage ikon) =>
        oge.ImageOptions.Image = Ikonlar.Resim(ikon, Px(20), Ikonlar.TekRenkPalet(Color.FromArgb(235, 245, 236), YesilTema.Koyu));

    private void menu_ElementClick(object sender, ElementClickEventArgs e)
    {
        if (e.Element.Style != ElementStyle.Item || !_menuModulleri.TryGetValue(e.Element, out var anahtar))
            return;

        if (!ModulGoster(anahtar))
            e.Handled = true;
    }

    // ------------------------------------------------------------------ İçerik ve durum çubuğu

    private (Panel ModulAlani, LabelControl Bildirim) IcerikAlaniniHazirla()
    {
        var modulAlani = new Panel { Dock = DockStyle.Fill, BackColor = YesilTema.Zemin };

        var durumCubugu = new Panel { Dock = DockStyle.Bottom, Height = Px(30), BackColor = YesilTema.Kart, Padding = Bosluk(16, 0, 16, 0) };
        durumCubugu.Paint += (_, e) =>
        {
            using var kalem = new Pen(YesilTema.Cizgi);
            e.Graphics.DrawLine(kalem, 0, 0, durumCubugu.Width, 0);
        };

        var veritabani = new LabelControl
        {
            Text = $"Veritabanı: SQLite · {System.IO.Path.GetFileName(VeritabaniServisi.DosyaYolu)}",
            ToolTip = VeritabaniServisi.DosyaYolu,
            Dock = DockStyle.Left,
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        veritabani.Appearance.ForeColor = YesilTema.SolukYazi;
        veritabani.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

        var kisayollar = new LabelControl
        {
            Text = "Kısayollar:  Ctrl+N yeni kayıt  ·  Ctrl+S kaydet  ·  Esc vazgeç  ·  Delete sil  ·  F5 yenile",
            Dock = DockStyle.Left,
            AutoSizeMode = LabelAutoSizeMode.Horizontal,
            Padding = Bosluk(28, 0, 0, 0)
        };
        kisayollar.Appearance.ForeColor = YesilTema.SolukYazi;
        kisayollar.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

        var bildirim = new LabelControl
        {
            Dock = DockStyle.Right,
            AutoSizeMode = LabelAutoSizeMode.Horizontal,
            Visible = false,
            Padding = Bosluk(12, 0, 12, 0)
        };
        bildirim.Appearance.Font = new Font("Segoe UI Semibold", 9.25f);
        bildirim.Appearance.ForeColor = YesilTema.Basarili;
        bildirim.Appearance.BackColor = YesilTema.BasariliZemin;
        bildirim.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;

        durumCubugu.Controls.Add(kisayollar);
        durumCubugu.Controls.Add(veritabani);
        durumCubugu.Controls.Add(bildirim);

        icerikAlani.Controls.Add(modulAlani);
        icerikAlani.Controls.Add(durumCubugu);
        return (modulAlani, bildirim);
    }

    private void BildirimGoster(string mesaj)
    {
        _bildirimEtiketi.Text = "✓  " + mesaj;
        _bildirimEtiketi.Visible = true;
        _bildirimZamanlayici.Stop();
        _bildirimZamanlayici.Start();
    }

    // ------------------------------------------------------------------ Ekranlar arası geçiş

    /// <summary>
    /// İstenen ekranı gösterir. Açık ekranda kaydedilmemiş değişiklik varsa ve kullanıcı vazgeçerse false döner.
    /// </summary>
    private bool ModulGoster(ModulAnahtari anahtar, string? filtre = null, int? kayitId = null,
        IReadOnlyDictionary<string, object?>? yeniKayitDegerleri = null)
    {
        _moduller.TryGetValue(anahtar, out var modul);
        if (_aktifModul is not null && _aktifModul != modul && !_aktifModul.AyrilabilirMi())
            return false;

        try
        {
            UseWaitCursor = true;
            if (modul is null)
            {
                modul = ModulTanimlari.Olustur(anahtar);
                modul.Bildirim += (_, mesaj) => BildirimGoster(mesaj);
                modul.VeriDegisti += (kaynak, _) =>
                {
                    foreach (var diger in _moduller.Values.Where(m => m != kaynak))
                        diger.YenilenmeliMi = true;
                };
                modul.GitIstegi += (_, istek) => ModulGoster(istek.Modul, istek.Filtre, istek.KayitId, istek.YeniKayitDegerleri);
                modul.Visible = false;
                _moduller[anahtar] = modul;
                _modulAlani.Controls.Add(modul);
            }

            // Gösterge paneli her açılışta güncel bilgiyi gösterir; diğerleri yalnızca veri değiştiyse yenilenir.
            if (modul.YenilenmeliMi || anahtar == ModulAnahtari.GostergePaneli)
                modul.Yenile();
            if (filtre is not null)
                modul.FiltreSec(filtre);

            modul.Visible = true;
            modul.BringToFront();
            foreach (var diger in _moduller.Values.Where(m => m != modul))
                diger.Visible = false;

            _aktifModul = modul;
            _aktifMenuOgesi = _menuModulleri.First(m => m.Value == anahtar).Key;
            menu.SelectedElement = _aktifMenuOgesi;
            Text = $"{modul.Baslik} · Sera Takip";

            // Kayıt seçme ve yeni kayıt açma, ekran göründükten sonra yapılır (odak ancak görünen kontrole verilebilir).
            if (kayitId is int id)
                modul.KaydaGit(id);
            if (yeniKayitDegerleri is not null)
                modul.YeniKayitBaslat(yeniKayitDegerleri);
            return true;
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(this, $"Ekran açılamadı:{Environment.NewLine}{ex.Message}", UygulamaAdi,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}
