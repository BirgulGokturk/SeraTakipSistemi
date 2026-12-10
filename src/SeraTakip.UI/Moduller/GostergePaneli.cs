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

        var kutucuklar = new TableLayoutPanel { Dock = DockStyle.Top, Height = Px(124), ColumnCount = 6, RowCount = 1, BackColor = YesilTema.Zemin, Padding = Bosluk(0, 0, 0, 14) };
        OzetKarti[] kartlar = [_ekimKarti, _bugunKarti, _gecikenKarti, _stokKarti, _hasatKarti, _ortamKarti];
        for (int i = 0; i < kartlar.Length; i++)
        {
            kutucuklar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / kartlar.Length));
            kartlar[i].Dock = DockStyle.Fill;
            kartlar[i].Margin = i == kartlar.Length - 1 ? new Padding(0) : Bosluk(0, 0, 12, 0);
            kutucuklar.Controls.Add(kartlar[i], i, 0);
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

        var izgara = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, BackColor = YesilTema.Zemin };
        izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
        izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
        izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        Yerlestir(izgara, _islerKarti, 0, 0, Bosluk(0, 0, 7, 7));
        Yerlestir(izgara, grafikKarti, 1, 0, Bosluk(7, 0, 0, 7));
        Yerlestir(izgara, seraKarti, 0, 1, Bosluk(0, 7, 7, 0));
        Yerlestir(izgara, hasatKarti, 1, 1, Bosluk(7, 7, 0, 0));

        var govde = new Panel { BackColor = YesilTema.Zemin, AutoScroll = true, AutoScrollMinSize = new Size(Px(1040), Px(640)) };
        izgara.Dock = DockStyle.Fill;
        govde.Controls.Add(izgara);
        govde.Controls.Add(kutucuklar);

        IcerikEkle(govde);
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
            Tablolar.SutunlariSigdir(_islerGorunumu);
            Tablolar.SutunlariSigdir(_hasatGorunumu);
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
            o.UyariVerenSeraSayisi > 0 ? "serada koşullar uygun değil" : "Tüm seralarda koşullar uygun",
            o.UyariVerenSeraSayisi > 0 ? YesilTema.Uyari : YesilTema.Basarili,
            o.UyariVerenSeraSayisi > 0 ? YesilTema.Uyari : YesilTema.Basarili);
    }

    // ------------------------------------------------------------------ Bugünün işleri

    private void IslerTablosunuHazirla()
    {
        var tip = typeof(BekleyenIs);
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.PlanlananTarih), "Tarih", 90).DisplayFormat.FormatString = "dd.MM";
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.BakimTuru));
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.Bitki));
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.Sera));
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.Personel));
        Tablolar.KolonEkle(_islerGorunumu, tip, nameof(BekleyenIs.DurumMetni), "Durum", 120);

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
            new BakimKaydiServisi().Tamamla(is_.BakimKaydiId);
            BildirimGonder($"{is_.BakimTuru} ({is_.Bitki} – {is_.Sera}) yapıldı olarak işaretlendi.");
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
        var grafik = new ChartControl { Dock = DockStyle.Fill, BackColor = YesilTema.Kart };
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
        var seraAdi = Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.SeraAdi), genislik: 110);
        var bitkiler = Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Bitkiler), genislik: 100);
        Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Sicaklik), "Sıcaklık", 70).DisplayFormat.FormatString = "0.0 °C";
        Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Nem), "Nem", 55).DisplayFormat.FormatString = "'%'0";
        Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.SonOlcumZamani), "Ölçüm", 100).DisplayFormat.FormatString = "dd.MM HH:mm";
        var degerlendirme = Tablolar.KolonEkle(_seraGorunumu, tip, nameof(SeraDurumu.Degerlendirme), genislik: 300);

        // Uzun metinler satıra sığmazsa kesilmek yerine alt satıra kayar.
        var cokSatirli = new RepositoryItemMemoEdit { WordWrap = true };
        _seraTablosu.RepositoryItems.Add(cokSatirli);
        seraAdi.ColumnEdit = cokSatirli;
        bitkiler.ColumnEdit = cokSatirli;
        degerlendirme.ColumnEdit = cokSatirli;
        _seraGorunumu.OptionsView.RowAutoHeight = true;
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
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.Bitki));
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.Sera));
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.TahminiHasatTarihi), "Tarih", 90);
        Tablolar.KolonEkle(_hasatGorunumu, tip, nameof(YaklasanHasat.KalanMetni), "Kalan", 110);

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

    private static void Yerlestir(TableLayoutPanel izgara, Control kontrol, int sutun, int satir, Padding bosluk)
    {
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = bosluk;
        izgara.Controls.Add(kontrol, sutun, satir);
    }
}
