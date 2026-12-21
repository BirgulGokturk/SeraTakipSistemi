using System.ComponentModel;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Moduller;

/// <summary>Uygulamadaki ekranlar (menüdeki her öğe bir modüldür).</summary>
internal enum ModulAnahtari
{
    GostergePaneli,
    Raporlar,
    SeraAsistani,
    Seralar,
    Ekimler,
    Hasatlar,
    BakimPlani,
    BakimTakvimi,
    OrtamOlcumleri,
    BitkiTurleri,
    BakimTurleri,
    Personel,
    Malzemeler
}

internal sealed class GitIstegiEventArgs(
    ModulAnahtari modul,
    string? filtre,
    int? kayitId = null,
    IReadOnlyDictionary<string, object?>? yeniKayitDegerleri = null) : EventArgs
{
    public ModulAnahtari Modul { get; } = modul;

    /// <summary>Açılan ekranda seçilecek hızlı filtrenin adı (ör. "Geciken").</summary>
    public string? Filtre { get; } = filtre;

    /// <summary>Açılan ekranda seçilecek kayıt.</summary>
    public int? KayitId { get; } = kayitId;

    /// <summary>Verilirse yeni kayıt formu bu değerlerle (özellik adı → değer) doldurulmuş olarak açılır.</summary>
    public IReadOnlyDictionary<string, object?>? YeniKayitDegerleri { get; } = yeniKayitDegerleri;
}

/// <summary>
/// Ana pencerenin içerik alanında gösterilen tüm ekranların ortak atası.
/// Üstte ikonlu bir başlık ve açıklama satırı çizer; içerik alt sınıflardan gelir.
/// </summary>
internal abstract class ModulKontrolu : XtraUserControl
{
    private readonly Panel _baslikAlani;

    protected ModulKontrolu(string baslik, string aciklama, SvgImage ikon)
    {
        Baslik = baslik;
        Dock = DockStyle.Fill;
        Appearance.BackColor = YesilTema.Zemin;
        Appearance.Options.UseBackColor = true;
        Padding = Bosluk(24, 16, 24, 16);

        _baslikAlani = new Panel { Dock = DockStyle.Top, Height = Px(64), BackColor = YesilTema.Zemin };

        var ikonKutusu = new SvgImageBox
        {
            SvgImage = ikon,
            Size = new Size(Px(40), Px(40)),
            Location = new Point(0, Px(4)),
            SizeMode = SvgImageSizeMode.Zoom,
            BackColor = YesilTema.Zemin
        };

        var baslikEtiketi = new LabelControl { Text = baslik, Location = new Point(Px(52), 0) };
        baslikEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 16f);
        baslikEtiketi.Appearance.ForeColor = YesilTema.Koyu;

        var aciklamaEtiketi = new LabelControl { Text = aciklama, Location = new Point(Px(53), Px(32)) };
        aciklamaEtiketi.Appearance.ForeColor = YesilTema.SolukYazi;

        BaslikSagi = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = YesilTema.Zemin,
            Padding = Bosluk(0, 8, 0, 0)
        };

        _baslikAlani.Controls.Add(ikonKutusu);
        _baslikAlani.Controls.Add(baslikEtiketi);
        _baslikAlani.Controls.Add(aciklamaEtiketi);
        _baslikAlani.Controls.Add(BaslikSagi);
        Controls.Add(_baslikAlani);
    }

    public string Baslik { get; }

    /// <summary>Başka bir ekranda veri değiştiğinde true yapılır; ekran gösterilince yenilenir.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool YenilenmeliMi { get; set; } = true;

    /// <summary>Başlığın sağındaki alan (tarih, özet bilgi vb.).</summary>
    protected FlowLayoutPanel BaslikSagi { get; }

    /// <summary>Kullanıcıya kısa bir bilgi göstermek için (ör. "Kaydedildi").</summary>
    public event EventHandler<string>? Bildirim;

    /// <summary>Bu ekranda bir kayıt eklendi, değişti ya da silindi.</summary>
    public event EventHandler? VeriDegisti;

    /// <summary>Başka bir ekrana geçilmesi isteniyor (ör. gösterge panelindeki bir kutucuğa tıklandı).</summary>
    public event EventHandler<GitIstegiEventArgs>? GitIstegi;

    /// <summary>Verileri veritabanından yeniden yükler.</summary>
    public abstract void Yenile();

    /// <summary>Ekrandaki hızlı filtrelerden adı verileni seçer (yoksa bir şey yapmaz).</summary>
    public virtual void FiltreSec(string filtreAdi)
    {
    }

    /// <summary>Kaydedilmemiş değişiklik varsa kullanıcıya sorar; ekrandan çıkılabilecekse true döner.</summary>
    public virtual bool AyrilabilirMi() => true;

    /// <summary>Belirtilen kaydı ekranda seçer (destekleyen ekranlarda).</summary>
    public virtual void KaydaGit(int kayitId)
    {
    }

    /// <summary>Yeni kayıt formunu verilen değerlerle doldurulmuş olarak açar (destekleyen ekranlarda).</summary>
    public virtual void YeniKayitBaslat(IReadOnlyDictionary<string, object?> degerler)
    {
    }

    // Not: WinForms yerleşimi sondan eklenen kontrolü önce yerleştirir.
    // Başlık hep en üstte, içerik (Fill) hep en son yerleşsin diye sıraları ayarlanır.

    /// <summary>Başlığın hemen altına, tam genişlikte bir alan (ör. araç çubuğu) ekler.</summary>
    protected void UstAlanEkle(Control alan)
    {
        alan.Dock = DockStyle.Top;
        Controls.Add(alan);
        _baslikAlani.SendToBack();
    }

    /// <summary>Kalan alanın tamamını kaplayan asıl içeriği ekler.</summary>
    protected void IcerikEkle(Control icerik)
    {
        icerik.Dock = DockStyle.Fill;
        Controls.Add(icerik);
        icerik.BringToFront();
    }

    protected void BildirimGonder(string mesaj) => Bildirim?.Invoke(this, mesaj);

    protected void VeriDegistiBildir() => VeriDegisti?.Invoke(this, EventArgs.Empty);

    protected void GitIste(ModulAnahtari modul, string? filtre = null, int? kayitId = null,
        IReadOnlyDictionary<string, object?>? yeniKayitDegerleri = null) =>
        GitIstegi?.Invoke(this, new GitIstegiEventArgs(modul, filtre, kayitId, yeniKayitDegerleri));

    /// <summary>Beklenmeyen hataları kullanıcıya anlaşılır biçimde gösterir.</summary>
    protected void HataGoster(string baslik, Exception ex) =>
        XtraMessageBox.Show(FindForm(), ex.Message, baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
}
