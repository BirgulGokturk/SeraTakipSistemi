using System.Diagnostics;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SeraTakip.Business.Exceptions;
using SeraTakip.Business.YapayZeka;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Forms;

/// <summary>
/// Sera Asistanı ayarları: Gemini API anahtarı, model seçimi ve bağlantı testi.
/// Anahtar yalnızca bu bilgisayarda, Windows hesabına özel şifreli olarak saklanır.
/// </summary>
internal sealed class AsistanAyarFormu : XtraForm
{
    private const string AnahtarAdresi = "https://aistudio.google.com/apikey";

    private readonly AsistanAyarlari _ayarlar;
    private readonly TextEdit _anahtar;
    private readonly CheckEdit _goster;
    private readonly ComboBoxEdit _model;
    private readonly SimpleButton _listeDugmesi;
    private readonly SimpleButton _testDugmesi;
    private readonly LabelControl _testSonucu;
    private CancellationTokenSource? _iptal;

    public AsistanAyarFormu(AsistanAyarlari ayarlar)
    {
        _ayarlar = ayarlar;

        Text = "Sera Asistanı ayarları";
        IconOptions.SvgImage = Ikonlar.Asistan;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(Px(600), Px(450));
        Padding = Bosluk(24, 20, 24, 16);
        Appearance.BackColor = YesilTema.Kart;
        Appearance.Options.UseBackColor = true;

        var govde = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            BackColor = YesilTema.Kart,
            AutoSize = false
        };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        // --- Anahtar
        govde.Controls.Add(Baslik("Gemini API anahtarı"), 0, 0);
        govde.SetColumnSpan(govde.GetControlFromPosition(0, 0)!, 2);

        _anahtar = new TextEdit { Dock = DockStyle.Fill, Margin = Bosluk(0, 4, 8, 0) };
        _anahtar.Properties.UseSystemPasswordChar = true;
        _anahtar.Properties.NullValuePrompt = "AIza… ile başlayan anahtarı yapıştırın";
        _anahtar.Text = ayarlar.KayitliAnahtar ?? string.Empty;
        _anahtar.Properties.Appearance.Font = new Font("Segoe UI", 10f);
        govde.Controls.Add(_anahtar, 0, 1);

        _goster = new CheckEdit { Text = "Göster", AutoSizeInLayoutControl = true, Margin = Bosluk(0, 6, 0, 0), Width = Px(80) };
        _goster.CheckedChanged += (_, _) => _anahtar.Properties.UseSystemPasswordChar = !_goster.Checked;
        govde.Controls.Add(_goster, 1, 1);

        var anahtarNotu = Not(
            $"Ücretsiz bir anahtarı <href={AnahtarAdresi}>Google AI Studio</href> sayfasından alabilirsiniz. " +
            "Anahtar bu bilgisayarda Windows hesabınıza özel olarak şifrelenip saklanır; veritabanına ya da proje klasörüne yazılmaz.");
        anahtarNotu.HyperlinkClick += (_, e) => Process.Start(new ProcessStartInfo(e.Link) { UseShellExecute = true });
        govde.Controls.Add(anahtarNotu, 0, 2);
        govde.SetColumnSpan(anahtarNotu, 2);

        if (ayarlar.Kaynak == AnahtarKaynagi.OrtamDegiskeni)
        {
            var ortamNotu = Not(
                $"<b>{AsistanAyarlari.OrtamDegiskeni}</b> ortam değişkeni tanımlı ve şu an o kullanılıyor " +
                $"({AsistanAyarlari.Maskele(ayarlar.EtkinAnahtar)}). Buraya girilen anahtar, ortam değişkeni kaldırılırsa kullanılır.",
                YesilTema.Bilgi);
            govde.Controls.Add(ortamNotu, 0, 3);
            govde.SetColumnSpan(ortamNotu, 2);
        }

        // --- Model
        var modelBasligi = Baslik("Model");
        modelBasligi.Margin = Bosluk(0, 18, 0, 0);
        govde.Controls.Add(modelBasligi, 0, 4);
        govde.SetColumnSpan(modelBasligi, 2);

        _model = new ComboBoxEdit { Dock = DockStyle.Fill, Margin = Bosluk(0, 4, 8, 0) };
        _model.Properties.TextEditStyle = TextEditStyles.Standard;
        _model.Properties.Items.AddRange(GeminiIstemcisi.OnerilenModeller.ToArray());
        _model.Properties.Appearance.Font = new Font("Segoe UI", 10f);
        _model.Text = ayarlar.Model;
        govde.Controls.Add(_model, 0, 5);

        _listeDugmesi = Dugmeler.Olustur("Listeyi getir", Ikonlar.Yenile, "Anahtarınızın kullanabildiği modelleri Google'dan getirir");
        _listeDugmesi.Margin = Bosluk(0, 2, 0, 0);
        _listeDugmesi.Click += async (_, _) => await ModelleriGetirAsync();
        govde.Controls.Add(_listeDugmesi, 1, 5);

        var modelNotu = Not($"Önerilen: <b>{GeminiIstemcisi.VarsayilanModel}</b> (hızlı, ücretsiz katmanda kullanılabilir). " +
                            "Kullanım sınırına takılırsanız başka bir model seçebilirsiniz.");
        govde.Controls.Add(modelNotu, 0, 6);
        govde.SetColumnSpan(modelNotu, 2);

        // --- Test
        _testDugmesi = Dugmeler.Olustur("Bağlantıyı test et", Ikonlar.Tamamla, "Anahtar ve modelle kısa bir deneme isteği gönderir");
        _testDugmesi.Margin = Bosluk(0, 18, 0, 0);
        _testDugmesi.Click += async (_, _) => await TestEtAsync();
        govde.Controls.Add(_testDugmesi, 0, 7);

        _testSonucu = Not(string.Empty);
        _testSonucu.Margin = Bosluk(0, 8, 0, 0);
        govde.Controls.Add(_testSonucu, 0, 8);
        govde.SetColumnSpan(_testSonucu, 2);

        for (int i = 0; i < 9; i++)
            govde.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // --- Alt düğmeler
        var alt = new Panel { Dock = DockStyle.Bottom, Height = Px(48), BackColor = YesilTema.Kart };
        var sag = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = YesilTema.Kart,
            Padding = Bosluk(0, 8, 0, 0)
        };
        var kaydet = Dugmeler.Olustur("Kaydet", Ikonlar.Kaydet, birincil: true);
        kaydet.Margin = Bosluk(8, 0, 0, 0);
        kaydet.Click += (_, _) => Kaydet();
        var vazgec = Dugmeler.Olustur("Vazgeç", Ikonlar.Vazgec);
        vazgec.Margin = Bosluk(8, 0, 0, 0);
        vazgec.DialogResult = DialogResult.Cancel;
        sag.Controls.Add(kaydet);
        sag.Controls.Add(vazgec);

        var sil = Dugmeler.Olustur("Kayıtlı anahtarı sil", Ikonlar.Sil, "Bu bilgisayarda saklanan anahtarı kaldırır");
        sil.Location = new Point(0, Px(8));
        sil.Enabled = !string.IsNullOrEmpty(ayarlar.KayitliAnahtar);
        sil.Click += (_, _) =>
        {
            _anahtar.Text = string.Empty;
            sil.Enabled = false;
        };

        alt.Controls.Add(sil);
        alt.Controls.Add(sag);

        Controls.Add(govde);
        Controls.Add(alt);
        AcceptButton = kaydet;
        CancelButton = vazgec;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _iptal?.Cancel();
        base.OnFormClosed(e);
    }

    private string GirilenAnahtar =>
        !string.IsNullOrWhiteSpace(_anahtar.Text) ? _anahtar.Text.Trim()
        : Environment.GetEnvironmentVariable(AsistanAyarlari.OrtamDegiskeni)?.Trim() ?? string.Empty;

    private string SecilenModel =>
        string.IsNullOrWhiteSpace(_model.Text) ? GeminiIstemcisi.VarsayilanModel : _model.Text.Trim();

    private async Task TestEtAsync()
    {
        if (string.IsNullOrWhiteSpace(GirilenAnahtar))
        {
            SonucYaz("Önce bir API anahtarı girin.", YesilTema.Kritik);
            return;
        }

        Mesgul(true);
        SonucYaz($"<b>{SecilenModel}</b> modeline deneme isteği gönderiliyor…", YesilTema.SolukYazi);
        try
        {
            var istemci = new GeminiIstemcisi(GirilenAnahtar, SecilenModel);
            var yanit = await istemci.YanitUretAsync("Kısa ve Türkçe yanıt ver.",
                [new SohbetMesaji(MesajRolu.Kullanici, "Bağlantı testi: yalnızca 'Bağlantı başarılı' yaz.")], Iptal());
            SonucYaz($"✓ Bağlantı başarılı. <b>{MarkdownHtml.Kacir(yanit.Model)}</b> yanıt verdi: " +
                     $"<i>{MarkdownHtml.Kacir(Kisalt(yanit.Metin, 80))}</i>", YesilTema.Basarili);
        }
        catch (YapayZekaException ex)
        {
            SonucYaz($"✗ {MarkdownHtml.Kacir(ex.Message)}<br><color=#5F6B60>{MarkdownHtml.Kacir(Kisalt(ex.Ayrinti ?? "", 160))}</color>",
                YesilTema.Kritik);
        }
        catch (OperationCanceledException)
        {
            // Pencere kapatıldı.
        }
        finally
        {
            if (!IsDisposed)
                Mesgul(false);
        }
    }

    private async Task ModelleriGetirAsync()
    {
        if (string.IsNullOrWhiteSpace(GirilenAnahtar))
        {
            SonucYaz("Modelleri listelemek için önce bir API anahtarı girin.", YesilTema.Kritik);
            return;
        }

        Mesgul(true);
        try
        {
            var modeller = await GeminiIstemcisi.ModelleriListeleAsync(GirilenAnahtar, Iptal());
            var gemini = modeller.Where(m => m.StartsWith("gemini", StringComparison.OrdinalIgnoreCase)).ToList();
            if (gemini.Count == 0)
            {
                SonucYaz("Bu anahtarla kullanılabilen bir Gemini modeli bulunamadı.", YesilTema.Uyari);
                return;
            }

            string secili = SecilenModel;
            _model.Properties.Items.Clear();
            _model.Properties.Items.AddRange(gemini.ToArray());
            _model.Text = secili;
            SonucYaz($"{gemini.Count} model bulundu; listeden seçebilirsiniz.", YesilTema.Basarili);
            _model.ShowPopup();
        }
        catch (YapayZekaException ex)
        {
            SonucYaz($"✗ {MarkdownHtml.Kacir(ex.Message)}", YesilTema.Kritik);
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            if (!IsDisposed)
                Mesgul(false);
        }
    }

    private void Kaydet()
    {
        _ayarlar.KayitliAnahtar = string.IsNullOrWhiteSpace(_anahtar.Text) ? null : _anahtar.Text.Trim();
        _ayarlar.Model = SecilenModel;
        try
        {
            _ayarlar.Kaydet();
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or System.Security.Cryptography.CryptographicException)
        {
            XtraMessageBox.Show(this, "Ayarlar kaydedilemedi: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        DialogResult = DialogResult.OK;
    }

    private CancellationToken Iptal()
    {
        _iptal?.Dispose();
        _iptal = new CancellationTokenSource();
        return _iptal.Token;
    }

    private void Mesgul(bool mesgul)
    {
        _testDugmesi.Enabled = !mesgul;
        _listeDugmesi.Enabled = !mesgul;
        UseWaitCursor = mesgul;
    }

    private void SonucYaz(string html, Color renk)
    {
        _testSonucu.Appearance.ForeColor = renk;
        _testSonucu.Text = html;
    }

    private static string Kisalt(string metin, int uzunluk)
    {
        metin = metin.ReplaceLineEndings(" ").Trim();
        return metin.Length <= uzunluk ? metin : metin[..uzunluk] + "…";
    }

    private static LabelControl Baslik(string metin)
    {
        var etiket = new LabelControl { Text = metin, Margin = Bosluk(0, 0, 0, 0) };
        etiket.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        etiket.Appearance.ForeColor = YesilTema.Yazi;
        return etiket;
    }

    private static LabelControl Not(string html, Color? renk = null)
    {
        var etiket = new LabelControl
        {
            AllowHtmlString = true,
            Text = html,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Dock = DockStyle.Fill,
            Margin = Bosluk(0, 6, 0, 0)
        };
        etiket.Appearance.ForeColor = renk ?? YesilTema.SolukYazi;
        etiket.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        return etiket;
    }
}
