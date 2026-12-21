using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using SeraTakip.Business.Exceptions;
using SeraTakip.Business.Models;
using SeraTakip.Business.Services;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Moduller;

/// <summary>
/// Açılış ekranı: günün özeti, bekleyen bakımlar, sıcaklık/nem grafiği, seraların durumu ve yaklaşan hasatlar.
/// Kutucuklara tıklanınca ilgili ekran, uygun filtreyle açılır.
/// </summary>
internal sealed class GostergePaneli : ModulKontrolu
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly GostergePaneliServisi _servis = new();
    private readonly LabelControl _tarihEtiketi;

    private readonly OzetKarti _ekimKarti;
    private readonly OzetKarti _bugunKarti;
    private readonly OzetKarti _gecikenKarti;
    private readonly OzetKarti _stokKarti;
    private readonly OzetKarti _hasatKarti;
    private readonly OzetKarti _ortamKarti;

    private readonly KartPanel _islerKarti;
    private readonly DevExpress.XtraGrid.GridControl _islerTablosu;
    private readonly GridView _islerGorunumu;
    private readonly SimpleButton _btnTamamla;

    private readonly ChartControl _grafik;
    private readonly CheckButton _btnSicaklik;

    private readonly DevExpress.XtraGrid.GridControl _seraTablosu;
    private readonly GridView _seraGorunumu;
    private readonly DevExpress.XtraGrid.GridControl _hasatTablosu;
    private readonly GridView _hasatGorunumu;

    private GostergeOzeti? _ozet;

    public GostergePaneli()
        : base("Gösterge paneli", "Seralarınızın bugünkü durumu, bekleyen işler ve son ölçümler bir arada.", Ikonlar.GostergePaneli)
    {
        _tarihEtiketi = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Default };
        _tarihEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
        _tarihEtiketi.Appearance.ForeColor = YesilTema.Ana;
        var btnYenile = Dugmeler.Olustur("Yenile", Ikonlar.Yenile, "Bilgileri yenile (F5)");
        btnYenile.Margin = Bosluk(16, 0, 0, 0);
        btnYenile.Click += (_, _) => Yenile();
        BaslikSagi.Controls.Add(btnYenile);
        BaslikSagi.Controls.Add(new Panel { Width = Px(1), Height = Px(1), BackColor = YesilTema.Zemin, Margin = new Padding(0) });
        BaslikSagi.Controls.Add(_tarihEtiketi);
        _tarihEtiketi.Margin = Bosluk(0, 10, 0, 0);

        // --- 1. satır: özet kutucukları ---
        _ekimKarti = Kutucuk("Devam eden ekim", Ikonlar.Fide, ModulAnahtari.Ekimler, "Devam eden");
        _bugunKarti = Kutucuk("Bugünkü bakım", Ikonlar.BakimPlani, ModulAnahtari.BakimPlani, "Bugün");
        _gecikenKarti = Kutucuk("Geciken bakım", Ikonlar.Uyari, ModulAnahtari.BakimPlani, "Geciken");
        _stokKarti = Kutucuk("Kritik stok", Ikonlar.Malzeme, ModulAnahtari.Malzemeler, "Kritik stok");
        _hasatKarti = Kutucuk("Bu ayki hasat", Ikonlar.Hasat, ModulAnahtari.Hasatlar, "Bu ay");
        _ortamKarti = Kutucuk("Ortam uyarısı", Ikonlar.Sicaklik, ModulAnahtari.OrtamOlcumleri, null);

        // Panel sabit ölçülü bir tuval üzerine yerleşir: pencere büyüse de küçülse de kutucuklar,
        // tablolar ve yazılar aynı boyutta kalır. Pencere geniş ise tuval ortalanır, dar ise kaydırma çubuğu çıkar.
        var tuval = new Panel { BackColor = YesilTema.Zemin, Location = Point.Empty, Size = new Size(Px(TuvalGenisligi), Px(TuvalYuksekligi)) };

        OzetKarti[] kartlar = [_ekimKarti, _bugunKarti, _gecikenKarti, _stokKarti, _hasatKarti, _ortamKarti];
        for (int i = 0; i < kartlar.Length; i++)
        {
            kartlar[i].Bounds = Alan(i * (KutucukGenisligi + Aralik), 0, KutucukGenisligi, KutucukYuksekligi);
            tuval.Controls.Add(kartlar[i]);
        }

        // --- 2. satır: bekleyen işler + grafik ---
        (_islerTablosu, _islerGorunumu) = Tablolar.Olustur("Bugün için bekleyen bakım yok", "Geciken iş de bulunmuyor. Harika!");
        IslerTablosunuHazirla();
        _islerKarti = new KartPanel("Bugünün işleri", "Geciken ve bugün yapılması gereken bakımlar");
        _islerKarti.Icerik.Controls.Add(_islerTablosu);
        _btnTamamla = Dugmeler.Olustur("Yapıldı", Ikonlar.Tamamla, "Seçili bakımı yapıldı olarak işaretle", birincil: true);
        _btnTamamla.Margin = new Padding(0);
        _btnTamamla.Click += (_, _) => SeciliIsiTamamla();
        var btnTumu = Dugmeler.Olustur("Bakım planı", null, "Tüm bakımları göster");
        btnTumu.Click += (_, _) => GitIste(ModulAnahtari.BakimPlani, "Bekleyen");
        _islerKarti.SagAlan!.Controls.Add(_btnTamamla);
        _islerKarti.SagAlan.Controls.Add(btnTumu);

        _grafik = GrafikOlustur();
        var grafikKarti = new KartPanel("Sıcaklık ve nem", "Seraların son 7 günlük ölçümleri");
        grafikKarti.Icerik.Controls.Add(_grafik);
        _btnSicaklik = Dugmeler.Filtre("Sıcaklık");
        var btnNem = Dugmeler.Filtre("Nem");
        _btnSicaklik.Checked = true;
        _btnSicaklik.CheckedChanged += (_, _) => GrafigiDoldur();
        btnNem.Margin = new Padding(0);
        grafikKarti.SagAlan!.Controls.Add(btnNem);
        grafikKarti.SagAlan.Controls.Add(_btnSicaklik);

        // --- 3. satır: sera durumu + yaklaşan hasatlar ---
        (_seraTablosu, _seraGorunumu) = Tablolar.Olustur("Aktif sera bulunmuyor");
        SeraTablosunuHazirla();
        var seraKarti = new KartPanel("Sera durumu", "Son ölçümlerin, seradaki bitkilerin ideal koşullarıyla karşılaştırılması");
        seraKarti.Icerik.Controls.Add(_seraTablosu);

        (_hasatTablosu, _hasatGorunumu) = Tablolar.Olustur("Yaklaşan hasat yok", $"Önümüzdeki {GostergePaneliServisi.YaklasanHasatGunu} günde hasat beklenmiyor.");
        HasatTablosunuHazirla();
        var hasatKarti = new KartPanel("Yaklaşan hasatlar", $"Tahmini hasadı {GostergePaneliServisi.YaklasanHasatGunu} gün içinde olan ekimler");
        hasatKarti.Icerik.Controls.Add(_hasatTablosu);

        // 2 x 2 kart: solda işler ve sera durumu, sağda grafik ve hasatlar
        const int satir1 = KutucukYuksekligi + Aralik;
        const int satir2 = satir1 + UstKartYuksekligi + Aralik;
        const int sagSutun = SolSutunGenisligi + Aralik;
        const int sagSutunGenisligi = TuvalGenisligi - sagSutun;
        _islerKarti.Bounds = Alan(0, satir1, SolSutunGenisligi, UstKartYuksekligi);
        grafikKarti.Bounds = Alan(sagSutun, satir1, sagSutunGenisligi, UstKartYuksekligi);
        seraKarti.Bounds = Alan(0, satir2, SolSutunGenisligi, AltKartYuksekligi);
        hasatKarti.Bounds = Alan(sagSutun, satir2, sagSutunGenisligi, AltKartYuksekligi);
        foreach (var kart in new Control[] { _islerKarti, grafikKarti, seraKarti, hasatKarti })
        {
            kart.Margin = new Padding(0);
            tuval.Controls.Add(kart);
        }

        var govde = new Panel { BackColor = YesilTema.Zemin, AutoScroll = true };
        govde.Controls.Add(tuval);
        IcerikEkle(govde);
    }

    // Tuvalin ölçüleri (100% ekran ölçeğinde piksel). 125% ölçekli 1920x1080 ekranda tam ekran
    // açıldığında kaydırmadan sığar; daha küçük pencerelerde kaydırma çubuğu çıkar.
    private const int TuvalGenisligi = 1212;
    private const int KutucukGenisligi = 192;
    private const int KutucukYuksekligi = 108;
    private const int Aralik = 12;
    private const int SolSutunGenisligi = 654;
    private const int UstKartYuksekligi = 248;   // bekleyen işler tablosunda tam 4 satır görünür
    private const int AltKartYuksekligi = 256;   // sera durumu tablosunda 3 sera (iki satırlık) görünür
    private const int TuvalYuksekligi = KutucukYuksekligi + UstKartYuksekligi + AltKartYuksekligi + 2 * Aralik;

    private static Rectangle Alan(int x, int y, int genislik, int yukseklik) =>
        new(Px(x), Px(y), Px(genislik), Px(yukseklik));

    /// <summary>
    /// Tuval pencerede ortalansın diye yan boşluklar pencere genişliğine göre ayarlanır;
    /// başlık satırı da tuvalle aynı hizada kalır. İçeriğin ölçüsü değişmez.
    /// </summary>
    protected override void OnSizeChanged(EventArgs e)
    {
        int yanBosluk = Math.Max(Px(24), (Width - Px(TuvalGenisligi) - SystemInformation.VerticalScrollBarWidth) / 2);
        if (Padding.Left != yanBosluk)
            Padding = new Padding(yanBosluk, Px(16), yanBosluk, Px(16));
        base.OnSizeChanged(e);
    }

    public override void Yenile()
    {
        try
        {
            UseWaitCursor = true;
            _ozet = _servis.OzetGetir();
            _tarihEtiketi.Text = DateTime.Today.ToString("d MMMM yyyy, dddd", Turkce);
            KutucuklariDoldur(_ozet);
            _islerTablosu.DataSource = _ozet.BekleyenIsler;
            _seraTablosu.DataSource = _ozet.SeraDurumlari;
            _hasatTablosu.DataSource = _ozet.YaklasanHasatlar;
            _islerKarti.Aciklama = _ozet.BekleyenIsler.Count == 0
                ? "Geciken ve bugün yapılması gereken bakımlar"
                : $"{_ozet.BekleyenIsler.Count} iş bekliyor · bugün {_ozet.BugunTamamlananBakimSayisi} iş tamamlandı";
            _btnTamamla.Enabled = _ozet.BekleyenIsler.Count > 0;
            GrafigiDoldur();
            YenilenmeliMi = false;
        }
        catch (Exception ex)
        {
            HataGoster("Gösterge paneli yüklenemedi", ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5)
        {
            Yenile();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ------------------------------------------------------------------ Özet kutucukları

    private OzetKarti Kutucuk(string baslik, DevExpress.Utils.Svg.SvgImage ikon, ModulAnahtari hedef, string? filtre)
    {
        var kart = new OzetKarti(baslik, ikon);
        kart.Click += (_, _) => GitIste(hedef, filtre);
        return kart;
    }

    private void KutucuklariDoldur(GostergeOzeti o)
    {
        _ekimKarti.Guncelle(o.AktifEkimSayisi.ToString(Turkce),
            $"{o.ToplamFideSayisi:#,##0} fide · {o.AktifSeraSayisi} serada", YesilTema.Ana);

        _bugunKarti.Guncelle(o.BugunkuBakimSayisi.ToString(Turkce),
            o.BugunkuBakimSayisi == 0 && o.BugunTamamlananBakimSayisi == 0
                ? "Bugün planlı bakım yok"
                : $"{o.BugunTamamlananBakimSayisi} tanesi bugün yapıldı",
            YesilTema.Bilgi);

        _gecikenKarti.Guncelle(o.GecikenBakimSayisi.ToString(Turkce),
            o.GecikenBakimSayisi > 0 ? "Hemen ilgilenilmeli" : "Geciken iş yok",
            o.GecikenBakimSayisi > 0 ? YesilTema.Kritik : YesilTema.Basarili,
            o.GecikenBakimSayisi > 0 ? YesilTema.Kritik : YesilTema.Basarili);

        _stokKarti.Guncelle(o.KritikStokSayisi.ToString(Turkce),
            o.KritikStokSayisi > 0 ? "Sipariş verilmeli" : "Stoklar yeterli",
            o.KritikStokSayisi > 0 ? YesilTema.Uyari : YesilTema.Basarili,
            o.KritikStokSayisi > 0 ? YesilTema.Uyari : YesilTema.Basarili);

        _hasatKarti.Guncelle($"{o.BuAyHasatKg:#,##0.#} kg",
            o.YaklasanHasatSayisi > 0 ? $"{o.YaklasanHasatSayisi} ekimin hasadı yaklaşıyor" : "Yaklaşan hasat yok",
            YesilTema.Ana);

        _ortamKarti.Guncelle(o.UyariVerenSeraSayisi.ToString(Turkce),
            o.UyariVerenSeraSayisi > 0 ? "serada koşullar uygun değil" : "Tüm seralar uygun",
            o.UyariVerenSeraSayisi > 0 ? YesilTema.Uyari : YesilTema.Basarili,
            o.UyariVerenSeraSayisi > 0 ? YesilTema.Uyari : YesilTema.Basarili);
    }

    // ------------------------------------------------------------------ Bugünün işleri

    private void IslerTablosunuHazirla()
    {
        // Sütun genişlikleri sabittir (toplamı tablonun genişliği); veriye göre değişmez.
        var tip = typeof(BekleyenIs);
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.PlanlananTarih), "Tarih", 62).DisplayFormat.FormatString = "dd.MM";
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.BakimTuru), genislik: 108);
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.Bitki), genislik: 88);
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.Sera), genislik: 142);
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.Personel), genislik: 108);
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.DurumMetni), "Durum", 114);

        _islerGorunumu.CustomDrawCell += (_, e) =>
        {
            if (_islerGorunumu.GetRow(e.RowHandle) is not BekleyenIs is_)
                return;

            if (e.Column.FieldName == nameof(BekleyenIs.DurumMetni))
            {
                e.DisplayText = string.Empty;
                e.DefaultDraw();
                DurumCizimi.RozetCiz(e.Cache, e.Bounds,
                    new Rozet(is_.DurumMetni, is_.GecikmeGun > 0 ? Durum.Kritik : Durum.Uyari), e.Appearance.Font);
                e.Handled = true;
            }
            else if (e.Column.FieldName == nameof(BekleyenIs.BakimTuru))
            {
                string metin = is_.BakimTuru;
                e.DisplayText = string.Empty;
                e.DefaultDraw();
                DurumCizimi.NoktaliMetinCiz(e.Cache, e.Bounds, metin, YesilTema.RenkOku(is_.RenkKodu, YesilTema.Ana),
                    e.Appearance.ForeColor, e.Appearance.Font);
                e.Handled = true;
            }
        };

        _islerGorunumu.DoubleClick += (_, _) =>
        {
            if (_islerGorunumu.GetFocusedRow() is BekleyenIs)
                SeciliIsiTamamla();
        };
    }

    private void SeciliIsiTamamla()
    {
        if (_islerGorunumu.GetFocusedRow() is not BekleyenIs is_)
            return;

        try
        {
            string? stokNotu = new BakimKaydiServisi().Tamamla(is_.BakimKaydiId);
            BildirimGonder($"{is_.BakimTuru} ({is_.Bitki} – {is_.Sera}) yapıldı olarak işaretlendi." +
                           (stokNotu is null ? string.Empty : " " + stokNotu));
            VeriDegistiBildir();
            Yenile();
        }
        catch (Exception ex) when (ex is IsKuraliException or GecersizVeriException)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Bakım tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            HataGoster("Bakım tamamlanamadı", ex);
        }
    }

    // ------------------------------------------------------------------ Grafik

    private static ChartControl GrafikOlustur()
    {
        // Uyarlanır yerleşim kapalı: grafik öğeleri (gösterge, eksen yazıları) boyuta göre gizlenip küçülmez.
        var grafik = new ChartControl { Dock = DockStyle.Fill, BackColor = YesilTema.Kart, AutoLayout = false };
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.Legend.Visibility = DefaultBoolean.True;
        grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
        grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
        grafik.Legend.Direction = LegendDirection.LeftToRight;
        grafik.Legend.Border.Visibility = DefaultBoolean.False;
        grafik.Legend.BackColor = Color.Transparent;
        grafik.CrosshairOptions.ShowArgumentLine = true;
        grafik.CrosshairOptions.GroupHeaderPattern = "{A:dd.MM.yyyy HH:mm}";
        grafik.EmptyChartText.Text = "Son 7 günde ölçüm yok";
        return grafik;
    }

    private void GrafigiDoldur()
    {
        if (_ozet is null)
            return;

        bool sicaklik = _btnSicaklik.Checked;
        _grafik.BeginInit();
        try
        {
            _grafik.Series.Clear();
            int renkSirasi = 0;
            foreach (var sera in _ozet.SonOlcumler.GroupBy(o => o.Sera).OrderBy(g => g.Key))
            {
                var seri = new Series(sera.Key, ViewType.Spline) { ArgumentScaleType = ScaleType.DateTime };
                foreach (var olcum in sera)
                    seri.Points.Add(new SeriesPoint(olcum.Zaman, sicaklik ? (double)olcum.Sicaklik : olcum.Nem));

                var gorunum = (SplineSeriesView)seri.View;
                gorunum.Color = YesilTema.GrafikRenkleri[renkSirasi++ % YesilTema.GrafikRenkleri.Length];
                gorunum.LineStyle.Thickness = 2;
                gorunum.MarkerVisibility = DefaultBoolean.False;
                seri.CrosshairLabelPattern = sicaklik ? "{S}: {V:0.0} °C" : "{S}: %{V:0}";
                _grafik.Series.Add(seri);
            }
        }
        finally
        {
            _grafik.EndInit();
        }

        if (_grafik.Diagram is XYDiagram diyagram)
        {
            diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Hour;
            diyagram.AxisX.DateTimeScaleOptions.GridAlignment = DateTimeGridAlignment.Day;
            diyagram.AxisX.Label.TextPattern = "{A:dd.MM}";
            diyagram.AxisX.GridLines.Visible = false;
            diyagram.AxisY.WholeRange.AlwaysShowZeroLevel = false;
            diyagram.AxisY.Label.TextPattern = sicaklik ? "{V:0} °C" : "%{V:0}";
            diyagram.AxisY.GridLines.Color = YesilTema.Cizgi;
            diyagram.DefaultPane.BorderVisible = false;
            diyagram.DefaultPane.BackColor = YesilTema.Kart;
        }
    }

    // ------------------------------------------------------------------ Sera durumu ve hasatlar

    private void SeraTablosunuHazirla()
    {
        var tip = typeof(SeraDurumu);
        var seraAdi = Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.SeraAdi), genislik: 138);
        var bitkiler = Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Bitkiler), genislik: 112);
        Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Sicaklik), "Sıcaklık", 64).DisplayFormat.FormatString = "0.0 °C";
        Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Nem), "Nem", 46).DisplayFormat.FormatString = "'%'0";
        var olcum = Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.SonOlcumZamani), "Ölçüm", 62);
        var degerlendirme = Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Degerlendirme), genislik: 200);

        // Ölçüm zamanı kısa gösterilir: bugünse yalnızca saat, değilse gün ve ay.
        _seraGorunumu.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Column == olcum && e.Value is DateTime zaman)
                e.DisplayText = zaman.Date == DateTime.Today ? zaman.ToString("HH:mm") : zaman.ToString("dd.MM");
        };

        // Satırlar sabit yükseklikte (iki satır yazı sığar); uzun metinler alt satıra kayar, tablo veriye göre uzayıp kısalmaz.
        var cokSatirli = new RepositoryItemMemoEdit { WordWrap = true };
        _seraTablosu.RepositoryItems.Add(cokSatirli);
        seraAdi.ColumnEdit = cokSatirli;
        bitkiler.ColumnEdit = cokSatirli;
        degerlendirme.ColumnEdit = cokSatirli;
        _seraGorunumu.OptionsView.RowAutoHeight = false;
        _seraGorunumu.RowHeight = Px(48);
        _seraGorunumu.Appearance.Row.TextOptions.VAlignment = VertAlignment.Top;

        _seraGorunumu.RowCellStyle += (_, e) =>
        {
            if (e.Column != degerlendirme || _seraGorunumu.GetRow(e.RowHandle) is not SeraDurumu durum)
                return;

            e.Appearance.ForeColor = durum.Uygunluk switch
            {
                OrtamUygunlugu.Uygun => YesilTema.Basarili,
                OrtamUygunlugu.Uyari => YesilTema.Uyari,
                _ => YesilTema.Pasif
            };
        };
    }

    private void HasatTablosunuHazirla()
    {
        var tip = typeof(YaklasanHasat);
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.Bitki), genislik: 104);
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.Sera), genislik: 168);
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.TahminiHasatTarihi), "Tarih", 100);
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.KalanMetni), "Kalan", 136);

        _hasatGorunumu.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName != nameof(YaklasanHasat.KalanMetni) || _hasatGorunumu.GetRow(e.RowHandle) is not YaklasanHasat hasat)
                return;

            var durum = hasat.KalanGun switch
            {
                < 0 => Durum.Uyari,
                <= 3 => Durum.Basarili,
                _ => Durum.Bilgi
            };
            e.DisplayText = string.Empty;
            e.DefaultDraw();
            DurumCizimi.RozetCiz(e.Cache, e.Bounds, new Rozet(hasat.KalanMetni, durum), e.Appearance.Font);
            e.Handled = true;
        };
    }

}
