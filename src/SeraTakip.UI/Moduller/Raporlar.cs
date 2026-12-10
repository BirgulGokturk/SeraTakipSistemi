using System.Diagnostics;
using System.Globalization;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SeraTakip.Business.Models;
using SeraTakip.Business.Services;
using SeraTakip.Entities.Concrete;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;
using SeraTakip.UI.Yazdirma;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Moduller;

/// <summary>
/// Seçilen dönem için hasat ve bakım analizleri (özet kutucukları, grafikler)
/// ve yazdırılabilir / PDF olarak kaydedilebilir raporlar.
/// </summary>
internal sealed class Raporlar : ModulKontrolu
{
    private enum Donem
    {
        BuAy,
        Son3Ay,
        Son6Ay,
        BuYil,
        Tumu
    }

    private enum BakimGruplama
    {
        Tur,
        Sorumlu,
        Sera
    }

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly RaporServisi _servis = new();
    private readonly KayitServisi<BitkiTuru> _bitkiServisi = new();

    private readonly LabelControl _donemEtiketi;
    private readonly OzetKarti _hasatKarti;
    private readonly OzetKarti _tamamlamaKarti;
    private readonly OzetKarti _zamanindaKarti;
    private readonly OzetKarti _gecikenKarti;
    private readonly OzetKarti _stokKarti;
    private readonly KartPanel _hasatGrafikKarti;
    private readonly ChartControl _hasatGrafigi;
    private readonly ChartControl _bakimGrafigi;
    private readonly KartPanel _raporKarti;

    private Donem _donem = Donem.Son3Ay;
    private BakimGruplama _gruplama = BakimGruplama.Tur;
    private AnalizOzeti? _ozet;

    public Raporlar()
        : base("Raporlar",
            "Seçtiğiniz dönemin hasat ve bakım özetini görün; raporları önizleyip yazdırın ya da PDF olarak kaydedin.",
            Ikonlar.Rapor)
    {
        // --- Araç çubuğu: dönem seçimi ---
        var donemler = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false, BackColor = YesilTema.Zemin };
        foreach (var (donem, ad) in new[]
                 {
                     (Donem.BuAy, "Bu ay"), (Donem.Son3Ay, "Son 3 ay"), (Donem.Son6Ay, "Son 6 ay"),
                     (Donem.BuYil, "Bu yıl"), (Donem.Tumu, "Tüm kayıtlar")
                 })
        {
            var dugme = Dugmeler.Filtre(ad);
            dugme.Margin = Bosluk(0, 3, 6, 0);
            dugme.Checked = donem == _donem;
            dugme.CheckedChanged += (_, _) =>
            {
                if (!dugme.Checked)
                    return;
                _donem = donem;
                Yenile();
            };
            donemler.Controls.Add(dugme);
        }

        _donemEtiketi = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Horizontal, Margin = Bosluk(10, 8, 0, 0) };
        _donemEtiketi.Appearance.ForeColor = YesilTema.SolukYazi;
        donemler.Controls.Add(_donemEtiketi);

        var btnYenile = Dugmeler.Olustur("Yenile", Ikonlar.Yenile, "Verileri yeniden yükle (F5)");
        btnYenile.Dock = DockStyle.Right;
        btnYenile.Click += (_, _) => Yenile();

        var aracCubugu = new Panel { Height = Px(48), BackColor = YesilTema.Zemin, Padding = Bosluk(0, 0, 0, 12) };
        aracCubugu.Controls.Add(donemler);
        aracCubugu.Controls.Add(btnYenile);

        // --- 1. satır: özet kutucukları ---
        _hasatKarti = new OzetKarti("Toplam hasat", Ikonlar.Hasat);
        _tamamlamaKarti = new OzetKarti("Bakım tamamlama", Ikonlar.Tamamla);
        _zamanindaKarti = new OzetKarti("Zamanında yapılan", Ikonlar.Takvim);
        _gecikenKarti = new OzetKarti("Geciken bakım", Ikonlar.Uyari);
        _stokKarti = new OzetKarti("Kritik stok", Ikonlar.Malzeme);
        _hasatKarti.Click += (_, _) => GitIste(ModulAnahtari.Hasatlar);
        _gecikenKarti.Click += (_, _) => GitIste(ModulAnahtari.BakimPlani, "Geciken");
        _stokKarti.Click += (_, _) => GitIste(ModulAnahtari.Malzemeler, "Kritik stok");

        OzetKarti[] kartlar = [_hasatKarti, _tamamlamaKarti, _zamanindaKarti, _gecikenKarti, _stokKarti];
        var kutucuklar = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = kartlar.Length, RowCount = 1, BackColor = YesilTema.Zemin, Padding = Bosluk(0, 0, 0, 14) };
        for (int i = 0; i < kartlar.Length; i++)
        {
            kutucuklar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / kartlar.Length));
            kartlar[i].Dock = DockStyle.Fill;
            kartlar[i].Margin = i == kartlar.Length - 1 ? new Padding(0) : Bosluk(0, 0, 12, 0);
            kutucuklar.Controls.Add(kartlar[i], i, 0);
        }

        // --- 2. satır: grafikler ---
        _hasatGrafigi = GrafikOlustur("Bu dönemde hasat kaydı yok");
        _hasatGrafikKarti = new KartPanel("Hasat miktarı", " ");
        _hasatGrafikKarti.Icerik.Controls.Add(_hasatGrafigi);

        _bakimGrafigi = GrafikOlustur("Bu dönemde planlanmış bakım yok");
        var bakimKarti = new KartPanel("Bakımların durumu", "Dönemde planlanan bakımlar; en çok bakımı olan üstte");
        bakimKarti.Icerik.Controls.Add(_bakimGrafigi);
        // Sağdan sola dizilir: önce sondaki düğme eklenir.
        foreach (var (gruplama, ad) in new[] { (BakimGruplama.Sera, "Seraya göre"), (BakimGruplama.Sorumlu, "Sorumluya göre"), (BakimGruplama.Tur, "Türe göre") })
        {
            var dugme = Dugmeler.Filtre(ad);
            dugme.GroupIndex = 2;
            dugme.Checked = gruplama == _gruplama;
            dugme.Margin = gruplama == BakimGruplama.Sera ? new Padding(0) : Bosluk(0, 0, 6, 0);
            dugme.CheckedChanged += (_, _) =>
            {
                if (!dugme.Checked)
                    return;
                _gruplama = gruplama;
                BakimGrafiginiDoldur();
            };
            bakimKarti.SagAlan!.Controls.Add(dugme);
        }

        var grafikler = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 2, RowCount = 1, BackColor = YesilTema.Zemin };
        grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        grafikler.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _hasatGrafikKarti.Dock = DockStyle.Fill;
        bakimKarti.Dock = DockStyle.Fill;
        _hasatGrafikKarti.Margin = Bosluk(0, 0, 7, 0);
        bakimKarti.Margin = Bosluk(7, 0, 0, 0);
        grafikler.Controls.Add(_hasatGrafikKarti, 0, 0);
        grafikler.Controls.Add(bakimKarti, 1, 0);

        // --- 3. satır: yazdırılabilir raporlar ---
        _raporKarti = new KartPanel("Yazdırılabilir raporlar", " ");
        var raporlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, BackColor = YesilTema.Kart };
        for (int i = 0; i < 3; i++)
            raporlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
        raporlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raporlar.Controls.Add(RaporKutusu("Bakım raporu", Ikonlar.BakimPlani,
            "Seralara göre gruplanmış bakımlar; durum, sorumlu ve kullanılan malzemeyle.",
            () => RaporTanimlari.BakimRaporu(_servis, DonemAraligi())), 0, 0);
        raporlar.Controls.Add(RaporKutusu("Hasat raporu", Ikonlar.Hasat,
            "Bitkilere göre hasatlar; kalite bilgisi, ara toplamlar ve genel toplamla.",
            () => RaporTanimlari.HasatRaporu(_servis, DonemAraligi())), 1, 0);
        raporlar.Controls.Add(RaporKutusu("Stok durumu raporu", Ikonlar.Malzeme,
            "Malzemelerin güncel stokları; kritik seviyedekiler kırmızıyla. Dönemden bağımsızdır.",
            () => RaporTanimlari.StokRaporu(_servis)), 2, 0);
        raporlar.Controls[^1].Margin = new Padding(0);
        _raporKarti.Icerik.Controls.Add(raporlar);
        _raporKarti.Dock = DockStyle.Fill;
        _raporKarti.Margin = Bosluk(0, 14, 0, 0);

        // Üstte kutucuklar, ortada grafikler (kalan alan), altta raporlar. Pencere küçükse kaydırılır.
        var izgara = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = YesilTema.Zemin };
        izgara.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        izgara.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(124)));
        izgara.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        izgara.RowStyles.Add(new RowStyle(SizeType.Absolute, Px(178)));
        izgara.Controls.Add(kutucuklar, 0, 0);
        izgara.Controls.Add(grafikler, 0, 1);
        izgara.Controls.Add(_raporKarti, 0, 2);

        var govde = new Panel { BackColor = YesilTema.Zemin, AutoScroll = true, AutoScrollMinSize = new Size(Px(1040), Px(124 + 300 + 178)) };
        govde.Controls.Add(izgara);

        UstAlanEkle(aracCubugu);
        IcerikEkle(govde);
    }

    public override void Yenile()
    {
        try
        {
            UseWaitCursor = true;
            var donem = DonemAraligi();
            _ozet = _servis.AnalizGetir(donem);
            _donemEtiketi.Text = _donem == Donem.Tumu ? "Tüm kayıtlar" : TabloRaporu.DonemMetni(donem);
            _raporKarti.Aciklama = _donem == Donem.Tumu
                ? "Önizleyip yazdırın ya da PDF olarak kaydedin · Tüm kayıtlar"
                : $"Önizleyip yazdırın ya da PDF olarak kaydedin · Dönem: {TabloRaporu.DonemMetni(donem)}";

            KutucuklariDoldur(_ozet);
            HasatGrafiginiDoldur();
            BakimGrafiginiDoldur();
            YenilenmeliMi = false;
        }
        catch (Exception ex)
        {
            HataGoster("Rapor verileri yüklenemedi", ex);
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

    private RaporDonemi DonemAraligi()
    {
        var bugun = DateTime.Today;
        return _donem switch
        {
            Donem.BuAy => new RaporDonemi(new DateTime(bugun.Year, bugun.Month, 1), bugun),
            Donem.Son3Ay => new RaporDonemi(bugun.AddMonths(-3).AddDays(1), bugun),
            Donem.Son6Ay => new RaporDonemi(bugun.AddMonths(-6).AddDays(1), bugun),
            Donem.BuYil => new RaporDonemi(new DateTime(bugun.Year, 1, 1), bugun),
            _ => new RaporDonemi(new DateTime(2000, 1, 1), bugun)
        };
    }

    // ------------------------------------------------------------------ Özet kutucukları

    private void KutucuklariDoldur(AnalizOzeti o)
    {
        _hasatKarti.Guncelle($"{o.ToplamHasatKg.ToString("#,##0", Turkce)} kg",
            o.HasatSayisi == 0 ? "Bu dönemde hasat yok" : $"{o.HasatSayisi} hasat · en çok {o.EnCokHasatEdilen}",
            YesilTema.Ana);

        if (o.TamamlamaOrani is double oran)
        {
            _tamamlamaKarti.Guncelle(Yuzde(oran),
                $"{o.YapilanBakim} / {o.VadesiGelenBakim} vadesi gelen bakım yapıldı",
                oran >= 0.9 ? YesilTema.Basarili : oran >= 0.7 ? YesilTema.Uyari : YesilTema.Kritik);
        }
        else
        {
            _tamamlamaKarti.Guncelle("–", "Vadesi gelen bakım yok", YesilTema.Pasif);
        }

        if (o.ZamanindaOrani is double zamaninda)
        {
            _zamanindaKarti.Guncelle(Yuzde(zamaninda),
                $"{o.ZamanindaYapilanBakim} / {o.YapilanBakim} bakım gününde yapıldı",
                zamaninda >= 0.9 ? YesilTema.Basarili : zamaninda >= 0.7 ? YesilTema.Uyari : YesilTema.Kritik);
        }
        else
        {
            _zamanindaKarti.Guncelle("–", "Bu dönemde yapılan bakım yok", YesilTema.Pasif);
        }

        _gecikenKarti.Guncelle(o.GecikenBakim.ToString(Turkce),
            o.GecikenBakim == 0 ? "Geciken bakım yok" : "Planlanan günü geçmiş, yapılmamış",
            o.GecikenBakim == 0 ? YesilTema.Basarili : YesilTema.Kritik,
            o.GecikenBakim == 0 ? null : YesilTema.Kritik);

        _stokKarti.Guncelle(o.KritikStokSayisi.ToString(Turkce),
            o.KritikStokSayisi == 0 ? "Tüm stoklar yeterli (güncel)" : "Malzeme kritik seviyede (güncel)",
            o.KritikStokSayisi == 0 ? YesilTema.Basarili : YesilTema.Uyari);
    }

    private static string Yuzde(double oran) => "%" + Math.Round(oran * 100).ToString(Turkce);

    // ------------------------------------------------------------------ Grafikler

    private static ChartControl GrafikOlustur(string bosMetin)
    {
        var grafik = new ChartControl { Dock = DockStyle.Fill, BackColor = YesilTema.Kart };
        grafik.BorderOptions.Visibility = DefaultBoolean.False;
        grafik.Legend.Visibility = DefaultBoolean.True;
        grafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
        grafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
        grafik.Legend.Direction = LegendDirection.LeftToRight;
        grafik.Legend.Border.Visibility = DefaultBoolean.False;
        grafik.Legend.BackColor = Color.Transparent;
        grafik.Legend.TextColor = YesilTema.Yazi;
        grafik.EmptyChartText.Text = bosMetin;
        grafik.EmptyChartText.TextColor = YesilTema.SolukYazi;
        grafik.CrosshairOptions.ShowArgumentLine = false;
        grafik.CrosshairOptions.HighlightPoints = true;

        grafik.CustomizeStackedBarTotalLabel += (_, e) =>
        {
            if (e.TotalValue <= 0)
                e.Text = string.Empty;
        };

        // Değeri sıfır olan dilimler (o dönemde hasatı olmayan bitki vb.) ipucunda listelenmez.
        grafik.CustomDrawCrosshair += (_, e) =>
        {
            foreach (var grup in e.CrosshairElementGroups)
                foreach (var oge in grup.CrosshairElements)
                    oge.Visible = oge.SeriesPoint.Values[0] > 0;
        };
        return grafik;
    }

    /// <summary>Eksenleri sade ve temaya uygun hâle getirir (ızgara çizgileri soluk, eksen çizgisi yok).</summary>
    private static void EkseniHazirla(XYDiagram diyagram, string degerBicimi)
    {
        diyagram.DefaultPane.BorderVisible = false;
        diyagram.DefaultPane.BackColor = YesilTema.Kart;
        diyagram.AxisY.GridLines.Color = YesilTema.Cizgi;
        diyagram.AxisY.Visibility = DefaultBoolean.True;
        diyagram.AxisY.Color = Color.Transparent;
        diyagram.AxisY.Label.TextPattern = degerBicimi;
        diyagram.AxisY.Label.TextColor = YesilTema.SolukYazi;
        diyagram.AxisX.Color = YesilTema.Cizgi;
        diyagram.AxisX.Tickmarks.Visible = false;
        diyagram.AxisX.Tickmarks.MinorVisible = false;
        diyagram.AxisX.Label.TextColor = YesilTema.Yazi;
    }

    private static void BarGorunumu(StackedBarSeriesView gorunum, Color renk)
    {
        gorunum.Color = renk;
        gorunum.FillStyle.FillMode = FillMode.Solid;
        gorunum.BarWidth = 0.55;
        // Dilimler arasında kart renginde ince bir boşluk (kenarlık değil, ayraç).
        gorunum.Border.Visibility = DefaultBoolean.True;
        gorunum.Border.Color = YesilTema.Kart;
        gorunum.Border.Thickness = 1;
    }

    /// <summary>
    /// Hasatlar, bitkilere göre yığılmış sütunlar: kısa dönemlerde haftalık, uzun dönemlerde aylık.
    /// Her bitkinin rengi sabittir (bitki türünün kayıt sırasına göre), dönem değişince değişmez.
    /// </summary>
    private void HasatGrafiginiDoldur()
    {
        if (_ozet is null)
            return;

        var donem = _ozet.Donem;
        var hasatlar = _ozet.Hasatlar;
        var baslangic = _donem == Donem.Tumu && hasatlar.Count > 0 ? hasatlar.Min(h => h.Tarih) : donem.Baslangic;
        bool haftalik = (donem.Bitis - baslangic).TotalDays <= 100;
        _hasatGrafikKarti.Aciklama = haftalik
            ? "Bitkilere göre haftalık hasat (kg); sütun üstünde haftanın toplamı"
            : "Bitkilere göre aylık hasat (kg); sütun üstünde ayın toplamı";

        DateTime Kova(DateTime t) => haftalik ? t.AddDays(-(((int)t.DayOfWeek + 6) % 7)) : new DateTime(t.Year, t.Month, 1);
        var kovalar = new List<DateTime>();
        for (var k = Kova(baslangic); k <= donem.Bitis; k = haftalik ? k.AddDays(7) : k.AddMonths(1))
            kovalar.Add(k);

        string Etiket(DateTime k) => haftalik ? k.ToString("d MMM", Turkce) : k.ToString("MMM yyyy", Turkce);

        var renkSirasi = _bitkiServisi.Listele().OrderBy(b => b.Id).Select((b, i) => (b.Id, i)).ToDictionary(x => x.Id, x => x.i);

        _hasatGrafigi.BeginInit();
        try
        {
            _hasatGrafigi.Series.Clear();
            if (hasatlar.Count == 0)
                return;

            foreach (var bitki in hasatlar.GroupBy(h => (h.BitkiTuruId, h.Bitki)).OrderBy(g => renkSirasi.GetValueOrDefault(g.Key.BitkiTuruId)))
            {
                var seri = new Series(bitki.Key.Bitki, ViewType.StackedBar) { ArgumentScaleType = ScaleType.Qualitative };
                var kovaToplami = bitki.GroupBy(h => Kova(h.Tarih)).ToDictionary(g => g.Key, g => g.Sum(h => h.MiktarKg));
                foreach (var k in kovalar)
                    seri.Points.Add(new SeriesPoint(Etiket(k), (double)kovaToplami.GetValueOrDefault(k)));

                BarGorunumu((StackedBarSeriesView)seri.View, SeriRengi(renkSirasi.GetValueOrDefault(bitki.Key.BitkiTuruId)));
                seri.CrosshairLabelPattern = "{S}: {V:#,##0.#} kg";
                _hasatGrafigi.Series.Add(seri);
            }

            _hasatGrafigi.CrosshairOptions.GroupHeaderPattern = haftalik ? "{A} haftası" : "{A}";
        }
        finally
        {
            _hasatGrafigi.EndInit();
        }

        // Diyagram ilk seri eklendikten sonra oluşur; ayarlar EndInit'ten sonra yapılır.
        if (_hasatGrafigi.Diagram is XYDiagram diyagram)
        {
            EkseniHazirla(diyagram, "{V:#,##0} kg");
            diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = true;
            var toplam = diyagram.DefaultPane.StackedBarTotalLabel;
            toplam.Visible = true;
            toplam.ShowConnector = false;
            toplam.TextPattern = "{TV:#,##0} kg";
            toplam.TextColor = YesilTema.Yazi;
            toplam.Font = new Font("Segoe UI Semibold", 8.25f);
            toplam.BackColor = YesilTema.Kart; // saydam zeminde yazı üst üste çizilip kalınlaşıyor
            toplam.Border.Visibility = DefaultBoolean.False;
        }
    }

    /// <summary>Bakımların durum dağılımı: yatay yığılmış çubuklar, en kalabalık grup en üstte.</summary>
    private void BakimGrafiginiDoldur()
    {
        if (_ozet is null)
            return;

        var satirlar = _gruplama switch
        {
            BakimGruplama.Sorumlu => _ozet.Sorumlular,
            BakimGruplama.Sera => _ozet.Seralar,
            _ => _ozet.BakimTurleri
        };

        _bakimGrafigi.BeginInit();
        try
        {
            _bakimGrafigi.Series.Clear();
            if (satirlar.Count == 0)
                return;

            // Durum renkleri uygulamanın her yerinde aynı: yapıldı yeşil, bekliyor mavi, gecikti kırmızı, iptal gri.
            foreach (var (ad, renk, deger) in new (string, Color, Func<BakimDurumSatiri, int>)[]
                     {
                         ("Yapıldı", YesilTema.Basarili, s => s.Yapilan),
                         ("Bekliyor", YesilTema.Bilgi, s => s.Bekleyen),
                         ("Gecikti", YesilTema.Kritik, s => s.Geciken),
                         ("İptal", YesilTema.Pasif, s => s.Iptal)
                     })
            {
                if (satirlar.All(s => deger(s) == 0))
                    continue;

                var seri = new Series(ad, ViewType.StackedBar) { ArgumentScaleType = ScaleType.Qualitative };
                foreach (var satir in satirlar)
                    seri.Points.Add(new SeriesPoint($"{satir.Ad} ({satir.Toplam})", deger(satir)));
                BarGorunumu((StackedBarSeriesView)seri.View, renk);
                seri.CrosshairLabelPattern = "{S}: {V}";
                _bakimGrafigi.Series.Add(seri);
            }

            _bakimGrafigi.CrosshairOptions.GroupHeaderPattern = "{A}";
        }
        finally
        {
            _bakimGrafigi.EndInit();
        }

        if (_bakimGrafigi.Diagram is XYDiagram diyagram)
        {
            EkseniHazirla(diyagram, "{V:#,##0}");
            diyagram.Rotated = true;
            diyagram.AxisX.Reverse = true; // ilk (en kalabalık) grup en üstte
        }
    }

    private static Color SeriRengi(int sira) => YesilTema.GrafikRenkleri[sira % YesilTema.GrafikRenkleri.Length];

    // ------------------------------------------------------------------ Yazdırılabilir raporlar

    private Panel RaporKutusu(string baslik, SvgImage ikon, string aciklama, Func<TabloRaporu> olustur)
    {
        var kutu = new Panel { Dock = DockStyle.Fill, BackColor = YesilTema.Zemin, Padding = Bosluk(12, 10, 12, 8), Margin = Bosluk(0, 0, 12, 0) };

        var baslikEtiketi = new LabelControl
        {
            Text = baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.None,
            Height = Px(30),
            ImageAlignToText = ImageAlignToText.LeftCenter,
            Padding = new Padding(0)
        };
        baslikEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 11f);
        baslikEtiketi.Appearance.ForeColor = YesilTema.Koyu;
        baslikEtiketi.ImageOptions.SvgImage = ikon;
        baslikEtiketi.ImageOptions.SvgImageSize = new Size(Px(22), Px(22));
        baslikEtiketi.IndentBetweenImageAndText = Px(8);

        var aciklamaEtiketi = new LabelControl
        {
            Text = aciklama,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = Bosluk(0, 6, 0, 0)
        };
        aciklamaEtiketi.Appearance.ForeColor = YesilTema.SolukYazi;
        aciklamaEtiketi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var btnOnizle = Dugmeler.Olustur("Önizle", Ikonlar.Yazdir, $"{baslik} önizlemesini aç; buradan yazdırabilir ya da Excel/Word dosyasına aktarabilirsiniz");
        var btnPdf = Dugmeler.Olustur("PDF", Ikonlar.Pdf, $"{baslik} PDF dosyası olarak kaydedilir");
        btnOnizle.Click += (_, _) => RaporuOnizle(olustur);
        btnPdf.Click += (_, _) => PdfKaydet(baslik, olustur);
        btnOnizle.Margin = Bosluk(0, 0, 6, 0);
        btnPdf.Margin = new Padding(0);

        // Başlık solda, düğmeler aynı satırda sağda; açıklama altta.
        var dugmeler = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false, BackColor = YesilTema.Zemin, Padding = new Padding(0) };
        dugmeler.Controls.AddRange([btnOnizle, btnPdf]);
        baslikEtiketi.Dock = DockStyle.Fill;
        var ustSatir = new Panel { Dock = DockStyle.Top, Height = Px(34), BackColor = YesilTema.Zemin };
        ustSatir.Controls.Add(baslikEtiketi);
        ustSatir.Controls.Add(dugmeler);

        kutu.Controls.Add(aciklamaEtiketi);
        kutu.Controls.Add(ustSatir);
        return kutu;
    }

    private TabloRaporu? RaporuHazirla(Func<TabloRaporu> olustur)
    {
        try
        {
            UseWaitCursor = true;
            var rapor = olustur();
            rapor.CreateDocument();
            return rapor;
        }
        catch (Exception ex)
        {
            HataGoster("Rapor hazırlanamadı", ex);
            return null;
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void RaporuOnizle(Func<TabloRaporu> olustur)
    {
        using var rapor = RaporuHazirla(olustur);
        if (rapor is null)
            return;

        using var arac = new ReportPrintTool(rapor);
        arac.ShowRibbonPreviewDialog();
    }

    private void PdfKaydet(string baslik, Func<TabloRaporu> olustur)
    {
        string onerilenAd = $"{baslik.Replace(' ', '_')}_{DateTime.Today:yyyy-MM-dd}.pdf";
        using var pencere = new SaveFileDialog
        {
            Title = $"{baslik} – PDF olarak kaydet",
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = onerilenAd,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (pencere.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        using var rapor = RaporuHazirla(olustur);
        if (rapor is null)
            return;

        try
        {
            var secenekler = new PdfExportOptions();
            secenekler.DocumentOptions.Title = baslik;
            secenekler.DocumentOptions.Author = "Sera Takip Sistemi";
            rapor.ExportToPdf(pencere.FileName, secenekler);
        }
        catch (Exception ex)
        {
            HataGoster("PDF kaydedilemedi", ex);
            return;
        }

        BildirimGonder($"{baslik} PDF olarak kaydedildi: {System.IO.Path.GetFileName(pencere.FileName)}");
        if (XtraMessageBox.Show(FindForm(), $"Rapor kaydedildi:\n{pencere.FileName}\n\nŞimdi açılsın mı?", "PDF hazır",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
        {
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }
    }
}
