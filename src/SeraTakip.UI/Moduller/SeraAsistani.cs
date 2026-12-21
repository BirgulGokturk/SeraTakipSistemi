using System.Diagnostics;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using SeraTakip.Business.Exceptions;
using SeraTakip.Business.Services;
using SeraTakip.Business.YapayZeka;
using SeraTakip.UI.Forms;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Moduller;

/// <summary>
/// Yapay zeka destekli "Sera Asistanı": seraların güncel kayıtlarını bilerek soruları yanıtlar
/// ve günün işleri, uyarıları ve önerilerinden oluşan kısa bir özet hazırlar (Google Gemini API).
/// </summary>
internal sealed class SeraAsistani : ModulKontrolu
{
    // Düğme metni ve gönderilecek soru.
    private static readonly (string Etiket, string Soru)[] OrnekSorular =
    [
        ("Bugünün işleri", "Bugün öncelikli işler neler? Sorumlulara göre sırala."),
        ("Ortam sorunları", "Hangi serada sıcaklık ya da nem bitkiler için uygun değil? Ne yapmalıyım?"),
        ("Azalan stoklar", "Stokta azalan ya da kritik seviyedeki malzemeler hangileri? Ne kadar sipariş vermeliyim?"),
        ("Hasat planı", "Önümüzdeki iki haftanın hasat planı nedir?"),
        ("Geciken bakımlar", "Geciken bakımları önümüzdeki günlere nasıl dağıtalım? Kısa bir plan öner.")
    ];

    private readonly AsistanAyarlari _ayarlar = AsistanAyarlari.Yukle();
    private readonly List<SohbetMesaji> _gecmis = [];

    private readonly SohbetAkisi _akis;
    private readonly Panel _karsilama;
    private readonly LabelControl _karsilamaNotu;
    private readonly SimpleButton _anahtarDugmesi;
    private readonly MemoEdit _soru;
    private readonly SimpleButton _gonder;
    private readonly FlowLayoutPanel _oneriler;
    private readonly SimpleButton _temizle;

    private readonly KartPanel _ozetKarti;
    private readonly LabelControl _ozetEtiketi;
    private readonly LabelControl _ozetAlt;
    private readonly SimpleButton _ozetDugmesi;

    private readonly LabelControl _durumEtiketi;

    private CancellationTokenSource? _iptal;
    private bool _yanitBekleniyor;
    private bool _ozetHazirlaniyor;
    private string? _sonSoru;

    public SeraAsistani()
        : base("Sera Asistanı",
            "Yapay zeka destekli yardımcı: seralarınızın güncel kayıtlarına göre soru sorun, günün özetini alın.",
            Ikonlar.Asistan)
    {
        _temizle = Dugmeler.Olustur("Yeni sohbet", Ikonlar.Temizle, "Sohbeti silip yeni bir konuşma başlatır");
        _temizle.Margin = new Padding(0);
        _temizle.Click += (_, _) => SohbetiTemizle();
        BaslikSagi.Controls.Add(_temizle);

        // ---------------------------------------------------------- Sohbet kartı
        var sohbetKarti = new KartPanel("Sohbet", "Her soru, seralarınızın o anki kayıtlarıyla birlikte yanıtlanır")
        {
            Dock = DockStyle.Fill,
            Margin = Bosluk(0, 0, 7, 0)
        };

        _akis = new SohbetAkisi { Dock = DockStyle.Fill };
        _akis.BaglantiTiklandi += (_, adres) => BaglantiyaGit(adres);

        (_karsilama, _karsilamaNotu, _anahtarDugmesi) = KarsilamaOlustur();

        _oneriler = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            BackColor = YesilTema.Kart,
            Padding = Bosluk(0, 8, 0, 4)
        };
        foreach (var (etiket, soru) in OrnekSorular)
        {
            var dugme = Dugmeler.Olustur(etiket, null, soru);
            dugme.Height = Px(30);
            dugme.Margin = Bosluk(0, 0, 6, 6);
            Dugmeler.MetniAyarla(dugme, etiket);
            dugme.Click += (_, _) => SoruGonder(soru);
            _oneriler.Controls.Add(dugme);
        }

        _soru = new MemoEdit { Dock = DockStyle.Fill };
        _soru.Properties.NullValuePrompt = "Seralarınızla ilgili bir soru yazın…";
        _soru.Properties.NullValuePromptShowForEmptyValue = true;
        _soru.Properties.MaxLength = 2000;
        _soru.Properties.ScrollBars = ScrollBars.Vertical;
        _soru.Properties.Appearance.Font = new Font("Segoe UI", 10f);
        _soru.KeyDown += Soru_KeyDown;

        _gonder = Dugmeler.Olustur("Gönder", Ikonlar.Gonder, "Soruyu gönder (Enter)", birincil: true);
        _gonder.Dock = DockStyle.Right;
        _gonder.Width = Px(112);
        _gonder.Click += (_, _) =>
        {
            if (_yanitBekleniyor)
                _iptal?.Cancel();
            else
                SoruGonder(_soru.Text);
        };

        var girisSatiri = new Panel { Dock = DockStyle.Top, Height = Px(70), BackColor = YesilTema.Kart };
        var bosluk = new Panel { Dock = DockStyle.Right, Width = Px(8), BackColor = YesilTema.Kart };
        girisSatiri.Controls.Add(_soru);
        girisSatiri.Controls.Add(bosluk);
        girisSatiri.Controls.Add(_gonder);

        var ipucu = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = Bosluk(0, 6, 0, 0),
            Text = "Enter: gönder  ·  Shift+Enter: yeni satır  ·  Yanıtlar yapay zeka tarafından üretilir; önemli kararlardan önce kayıtları kontrol edin."
        };
        ipucu.Appearance.ForeColor = YesilTema.SolukYazi;
        ipucu.Appearance.Font = new Font("Segoe UI", 8.25f);
        ipucu.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var giris = new Panel { Dock = DockStyle.Bottom, AutoSize = true, BackColor = YesilTema.Kart, Padding = Bosluk(0, 4, 0, 0) };
        giris.Paint += (_, e) =>
        {
            using var kalem = new Pen(YesilTema.Cizgi);
            e.Graphics.DrawLine(kalem, 0, 0, giris.Width, 0);
        };
        // Dock.Top kontrolleri sondan başa yerleşir: öneriler en üstte, ipucu en altta.
        giris.Controls.Add(ipucu);
        giris.Controls.Add(girisSatiri);
        giris.Controls.Add(_oneriler);

        sohbetKarti.Icerik.Controls.Add(_akis);
        sohbetKarti.Icerik.Controls.Add(_karsilama);
        sohbetKarti.Icerik.Controls.Add(giris);
        _karsilama.BringToFront();

        // ---------------------------------------------------------- Günün özeti kartı
        _ozetKarti = new KartPanel("Günün özeti", "Öncelikli işler, uyarılar ve öneriler")
        {
            Dock = DockStyle.Fill,
            Margin = Bosluk(7, 0, 0, 0)
        };
        _ozetDugmesi = Dugmeler.Olustur("Oluştur", Ikonlar.Asistan, "Günün özetini yapay zekaya hazırlatır");
        _ozetDugmesi.Margin = new Padding(0);
        _ozetDugmesi.Click += (_, _) => OzetOlustur();
        _ozetKarti.SagAlan!.Controls.Add(_ozetDugmesi);

        var ozetKaydirma = new XtraScrollableControl { Dock = DockStyle.Fill };
        ozetKaydirma.Appearance.BackColor = YesilTema.Kart;
        ozetKaydirma.Appearance.Options.UseBackColor = true;
        _ozetEtiketi = new LabelControl
        {
            Dock = DockStyle.Top,
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = Bosluk(0, 4, 8, 4)
        };
        _ozetEtiketi.Appearance.Font = new Font("Segoe UI", 9.75f);
        _ozetEtiketi.Appearance.ForeColor = YesilTema.SolukYazi;
        _ozetEtiketi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _ozetEtiketi.HyperlinkClick += (_, e) => BaglantiyaGit(e.Link);
        ozetKaydirma.Controls.Add(_ozetEtiketi);

        _ozetAlt = new LabelControl { Dock = DockStyle.Bottom, AutoSizeMode = LabelAutoSizeMode.Vertical, Padding = Bosluk(0, 6, 0, 0) };
        _ozetAlt.Appearance.ForeColor = YesilTema.SolukYazi;
        _ozetAlt.Appearance.Font = new Font("Segoe UI", 8.25f);

        _ozetKarti.Icerik.Controls.Add(ozetKaydirma);
        _ozetKarti.Icerik.Controls.Add(_ozetAlt);

        // ---------------------------------------------------------- Bağlantı kartı
        var baglantiKarti = new KartPanel("Bağlantı ve gizlilik")
        {
            Dock = DockStyle.Fill,
            Margin = Bosluk(7, 14, 0, 0)
        };
        _durumEtiketi = new LabelControl
        {
            Dock = DockStyle.Top,
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = Bosluk(0, 0, 0, 8)
        };
        _durumEtiketi.Appearance.Font = new Font("Segoe UI", 9.75f);
        _durumEtiketi.Appearance.ForeColor = YesilTema.Yazi;
        _durumEtiketi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var baglantiDugmeleri = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            WrapContents = true,
            BackColor = YesilTema.Kart
        };
        var ayarlar2 = Dugmeler.Olustur("Ayarlar", Ikonlar.Ayarlar, "API anahtarı ve model");
        ayarlar2.Click += (_, _) => AyarlariAc();
        var veriler = Dugmeler.Olustur("Gönderilen veriler", Ikonlar.Belge, "Asistana her soruyla gönderilen veri özetini gösterir");
        veriler.Click += (_, _) => VerileriGoster();
        baglantiDugmeleri.Controls.Add(ayarlar2);
        baglantiDugmeleri.Controls.Add(veriler);

        var gizlilik = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = Bosluk(0, 10, 0, 0),
            Text = "Sorularınız ve seraların özet kayıtları (personel telefonları hariç) yanıt üretmek için Google Gemini'ye gönderilir. " +
                   "Asistan kayıt ekleyemez, değiştiremez ya da silemez."
        };
        gizlilik.Appearance.ForeColor = YesilTema.SolukYazi;
        gizlilik.Appearance.Font = new Font("Segoe UI", 8.25f);
        gizlilik.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        baglantiKarti.Icerik.Controls.Add(gizlilik);
        baglantiKarti.Icerik.Controls.Add(baglantiDugmeleri);
        baglantiKarti.Icerik.Controls.Add(_durumEtiketi);

        // ---------------------------------------------------------- Izgara
        var sag = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 1, RowCount = 2, BackColor = YesilTema.Zemin };
        sag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sag.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(268)));
        sag.Controls.Add(_ozetKarti, 0, 0);
        sag.Controls.Add(baglantiKarti, 0, 1);

        var izgara = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, BackColor = YesilTema.Zemin, Padding = Bosluk(0, 4, 0, 0) };
        izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63));
        izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37));
        izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        izgara.Controls.Add(sohbetKarti, 0, 0);
        izgara.Controls.Add(sag, 1, 0);
        IcerikEkle(izgara);

        OzetBos();
        DurumuGuncelle();
    }

    public override void Yenile()
    {
        DurumuGuncelle();
        YenilenmeliMi = false;
    }

    // ------------------------------------------------------------------ Sohbet

    private void Soru_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift && !e.Control)
        {
            e.SuppressKeyPress = true;
            if (!_yanitBekleniyor)
                SoruGonder(_soru.Text);
        }
    }

    private async void SoruGonder(string soru)
    {
        soru = soru.Trim();
        if (soru.Length == 0 || _yanitBekleniyor)
            return;

        if (!AnahtarHazirMi())
            return;

        _sonSoru = soru;
        _soru.Text = string.Empty;
        KarsilamayiGuncelle(sohbetVar: true);
        _akis.Ekle(BalonTuru.Kullanici, $"Siz  ·  {DateTime.Now:HH:mm}", MarkdownHtml.DuzMetin(soru));
        var bekleyen = _akis.Ekle(BalonTuru.Bekliyor, "Sera Asistanı", "Seralarınızın kayıtlarına bakıp yanıt hazırlıyorum");

        YanitBekleniyor(true);
        _iptal = new CancellationTokenSource();
        var kronometre = Stopwatch.StartNew();
        try
        {
            var servis = new SeraAsistaniServisi(_ayarlar.IstemciOlustur());
            var gecmis = _gecmis.ToList();
            var token = _iptal.Token;
            // Veri özeti veritabanından okunur; arayüz donmasın diye arka planda çalıştırılır.
            var yanit = await Task.Run(() => servis.SoruSorAsync(soru, gecmis, token), token);

            _akis.Kaldir(bekleyen);
            _akis.Ekle(BalonTuru.Asistan, $"Sera Asistanı  ·  {DateTime.Now:HH:mm}", MarkdownHtml.Donustur(yanit.Metin),
                AltBilgi(yanit, kronometre.Elapsed), yanit.Metin);
            _gecmis.Add(new SohbetMesaji(MesajRolu.Kullanici, soru));
            _gecmis.Add(new SohbetMesaji(MesajRolu.Asistan, yanit.Metin));
        }
        catch (OperationCanceledException)
        {
            _akis.Kaldir(bekleyen);
            _akis.Ekle(BalonTuru.Bilgi, "Sera Asistanı", "Yanıt durduruldu.");
        }
        catch (YapayZekaException ex)
        {
            _akis.Kaldir(bekleyen);
            _akis.Ekle(BalonTuru.Hata, $"Sera Asistanı  ·  {DateTime.Now:HH:mm}", HataHtml(ex));
        }
        catch (Exception ex)
        {
            _akis.Kaldir(bekleyen);
            _akis.Ekle(BalonTuru.Hata, "Sera Asistanı", "<b>Beklenmeyen bir hata oluştu.</b><br>" + MarkdownHtml.Kacir(ex.Message));
        }
        finally
        {
            YanitBekleniyor(false);
            _soru.Focus();
        }
    }

    private void SohbetiTemizle()
    {
        if (_yanitBekleniyor)
            _iptal?.Cancel();
        _akis.Temizle();
        _gecmis.Clear();
        KarsilamayiGuncelle(sohbetVar: false);
        _soru.Focus();
    }

    private void YanitBekleniyor(bool bekleniyor)
    {
        _yanitBekleniyor = bekleniyor;
        Dugmeler.MetniAyarla(_gonder, bekleniyor ? "Durdur" : "Gönder");
        _gonder.Width = Px(112);
        _gonder.ImageOptions.SvgImage = bekleniyor ? Ikonlar.Durdur : Ikonlar.Gonder;
        _gonder.ToolTip = bekleniyor ? "Yanıt beklemeyi durdur" : "Soruyu gönder (Enter)";
        foreach (var dugme in _oneriler.Controls.OfType<SimpleButton>())
            dugme.Enabled = !bekleniyor;
    }

    private static string AltBilgi(YapayZekaYaniti yanit, TimeSpan sure)
    {
        var parcalar = new List<string> { yanit.Model };
        if (yanit.GirdiToken is int girdi && yanit.CiktiToken is int cikti)
            parcalar.Add($"{girdi + cikti:N0} token");
        parcalar.Add($"{sure.TotalSeconds:0.0} sn");
        if (yanit.Kesildi)
            parcalar.Add("yanıt uzunluk sınırında kesildi");
        return string.Join("  ·  ", parcalar);
    }

    private static string HataHtml(YapayZekaException ex)
    {
        string html = "<b>Yanıt alınamadı.</b> " + MarkdownHtml.Kacir(ex.Message);
        html += ex.Tur switch
        {
            YapayZekaHataTuru.AnahtarYok or YapayZekaHataTuru.AnahtarGecersiz or YapayZekaHataTuru.IzinYok
                or YapayZekaHataTuru.ModelBulunamadi => "<br><href=ayarlar>Ayarları aç</href>",
            YapayZekaHataTuru.KotaAsildi or YapayZekaHataTuru.Baglanti or YapayZekaHataTuru.ZamanAsimi
                or YapayZekaHataTuru.SunucuHatasi or YapayZekaHataTuru.Diger => "<br><href=tekrar>Tekrar dene</href>",
            _ => string.Empty
        };
        return html;
    }

    // ------------------------------------------------------------------ Günün özeti

    private async void OzetOlustur()
    {
        if (_ozetHazirlaniyor || !AnahtarHazirMi())
            return;

        _ozetHazirlaniyor = true;
        _ozetDugmesi.Enabled = false;
        _ozetEtiketi.Appearance.ForeColor = YesilTema.SolukYazi;
        _ozetEtiketi.Text = "<i>Günün özeti hazırlanıyor…</i>";
        _ozetAlt.Text = string.Empty;
        try
        {
            var servis = new SeraAsistaniServisi(_ayarlar.IstemciOlustur());
            var yanit = await Task.Run(() => servis.GunlukOzetAsync());
            _ozetEtiketi.Appearance.ForeColor = YesilTema.Yazi;
            _ozetEtiketi.Text = MarkdownHtml.Donustur(yanit.Metin);
            _ozetAlt.Text = $"{DateTime.Now:dd.MM.yyyy HH:mm} itibarıyla  ·  {yanit.Model}";
            Dugmeler.MetniAyarla(_ozetDugmesi, "Yenile");
        }
        catch (YapayZekaException ex)
        {
            _ozetEtiketi.Appearance.ForeColor = YesilTema.Kritik;
            _ozetEtiketi.Text = HataHtml(ex);
        }
        catch (Exception ex)
        {
            _ozetEtiketi.Appearance.ForeColor = YesilTema.Kritik;
            _ozetEtiketi.Text = "<b>Özet hazırlanamadı.</b> " + MarkdownHtml.Kacir(ex.Message);
        }
        finally
        {
            _ozetHazirlaniyor = false;
            _ozetDugmesi.Enabled = true;
        }
    }

    private void OzetBos()
    {
        _ozetEtiketi.Appearance.ForeColor = YesilTema.SolukYazi;
        _ozetEtiketi.Text = "Bugün yapılması gereken ve geciken bakımların, ortam uyarılarının, kritik stokların ve " +
                            "yaklaşan hasatların kısa bir özetini hazırlamak için <b>Oluştur</b>'a tıklayın.";
        _ozetAlt.Text = string.Empty;
    }

    // ------------------------------------------------------------------ Bağlantı ve ayarlar

    private bool AnahtarHazirMi()
    {
        if (_ayarlar.HazirMi)
            return true;
        AyarlariAc();
        return _ayarlar.HazirMi;
    }

    private void AyarlariAc()
    {
        using var form = new AsistanAyarFormu(_ayarlar);
        if (form.ShowDialog(FindForm()) == DialogResult.OK)
            BildirimGonder("Sera Asistanı ayarları kaydedildi.");
        DurumuGuncelle();
    }

    private async void VerileriGoster()
    {
        try
        {
            UseWaitCursor = true;
            string ozet = await Task.Run(SeraAsistaniServisi.VeriOzetiOlustur);
            UseWaitCursor = false;
            using var form = new VeriOnizlemeFormu(SeraAsistaniServisi.SistemTalimati(ozet), "Google Gemini");
            form.ShowDialog(FindForm());
        }
        catch (Exception ex)
        {
            UseWaitCursor = false;
            HataGoster("Veriler hazırlanamadı", ex);
        }
    }

    private void BaglantiyaGit(string? adres)
    {
        switch (adres)
        {
            case null or "":
                return;
            case "ayarlar":
                AyarlariAc();
                return;
            case "tekrar" when _sonSoru is not null:
                SoruGonder(_sonSoru);
                return;
        }

        if (adres.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            adres.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
        {
            Process.Start(new ProcessStartInfo(adres) { UseShellExecute = true });
        }
    }

    private void DurumuGuncelle()
    {
        string durum = _ayarlar.HazirMi
            ? "<color=#2E7D32>●</color> <b>Hazır</b>"
            : "<color=#A85A00>●</color> <b>API anahtarı girilmedi</b>";

        string anahtar = _ayarlar.Kaynak switch
        {
            AnahtarKaynagi.OrtamDegiskeni => $"{AsistanAyarlari.Maskele(_ayarlar.EtkinAnahtar)} (ortam değişkeni)",
            AnahtarKaynagi.KayitliAnahtar => $"{AsistanAyarlari.Maskele(_ayarlar.EtkinAnahtar)} (bu bilgisayarda şifreli)",
            _ => "—"
        };

        string veriler;
        try
        {
            var ozet = new GostergePaneliServisi().OzetGetir();
            veriler = $"{ozet.AktifSeraSayisi} sera, {ozet.AktifEkimSayisi} aktif ekim, {ozet.BekleyenIsler.Count} bekleyen bakım, " +
                      $"{ozet.KritikStokSayisi} kritik stok";
        }
        catch (Exception)
        {
            veriler = "okunamadı";
        }

        _durumEtiketi.Text =
            $"{durum}<br>" +
            $"<color=#5F6B60>Servis:</color> Google Gemini<br>" +
            $"<color=#5F6B60>Model:</color> {MarkdownHtml.Kacir(_ayarlar.Model)}<br>" +
            $"<color=#5F6B60>Anahtar:</color> {MarkdownHtml.Kacir(anahtar)}<br>" +
            $"<color=#5F6B60>Asistanın gördüğü:</color> {veriler}";

        KarsilamayiGuncelle(_akis.MesajSayisi > 0);
    }

    // ------------------------------------------------------------------ Karşılama

    private (Panel Panel, LabelControl Not, SimpleButton Dugme) KarsilamaOlustur()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = YesilTema.Kart };
        var orta = new Panel { Size = new Size(Px(560), Px(300)), BackColor = YesilTema.Kart };

        var ikon = new DevExpress.XtraEditors.SvgImageBox
        {
            SvgImage = Ikonlar.Asistan,
            Size = new Size(Px(64), Px(64)),
            SizeMode = DevExpress.XtraEditors.SvgImageSizeMode.Zoom,
            BackColor = YesilTema.Kart,
            Location = new Point((orta.Width - Px(64)) / 2, 0)
        };

        var baslik = new LabelControl
        {
            Text = "Merhaba, ben Sera Asistanı",
            AutoSizeMode = LabelAutoSizeMode.None,
            Bounds = new Rectangle(0, Px(76), orta.Width, Px(30))
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 14f);
        baslik.Appearance.ForeColor = YesilTema.Koyu;
        baslik.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

        var metin = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Width = orta.Width,
            Location = new Point(0, Px(114)),
            Text = "Ekimleri, bakım planını, ortam ölçümlerini, stokları ve hasatları bilerek sorularınızı yanıtlarım. " +
                   "Aşağıdaki hızlı sorulardan birini seçebilir ya da kendi sorunuzu yazabilirsiniz."
        };
        metin.Appearance.Font = new Font("Segoe UI", 10f);
        metin.Appearance.ForeColor = YesilTema.SolukYazi;
        metin.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        metin.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var not = new LabelControl
        {
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Width = orta.Width,
            Location = new Point(0, Px(178)),
            Text = "Başlamak için bir <b>Google Gemini API anahtarı</b> girin (ücretsiz alınabilir)."
        };
        not.Appearance.ForeColor = YesilTema.Uyari;
        not.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        not.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var dugme = Dugmeler.Olustur("API anahtarını gir", Ikonlar.Anahtar, birincil: true);
        dugme.Location = new Point((orta.Width - dugme.Width) / 2, Px(210));
        dugme.Click += (_, _) => AyarlariAc();

        orta.Controls.AddRange([ikon, baslik, metin, not, dugme]);
        panel.Controls.Add(orta);
        panel.Resize += (_, _) => orta.Location = new Point(
            Math.Max(0, (panel.Width - orta.Width) / 2),
            Math.Max(0, (panel.Height - orta.Height) / 2 - Px(20)));
        return (panel, not, dugme);
    }

    private void KarsilamayiGuncelle(bool sohbetVar)
    {
        _karsilama.Visible = !sohbetVar;
        _karsilamaNotu.Visible = !_ayarlar.HazirMi;
        _anahtarDugmesi.Visible = !_ayarlar.HazirMi;
        _temizle.Enabled = sohbetVar;
    }
}
