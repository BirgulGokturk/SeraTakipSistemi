using System.Collections;
using System.Globalization;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SeraTakip.Business.Models;
using SeraTakip.UI.Tema;

namespace SeraTakip.UI.Yazdirma;

/// <summary>
/// Raporda bir sütun. <paramref name="Oran"/> sütunun genişlik payıdır (tüm sütunların toplamına oranlanır).
/// <paramref name="RenkIfadesi"/> verilirse hücre yazısının rengi bu ifadeyle hesaplanır (ör. gecikenler kırmızı).
/// </summary>
internal sealed record RaporSutunu(
    string Alan,
    string Baslik,
    float Oran,
    string? Bicim = null,
    bool SagaYasli = false,
    bool Toplanir = false,
    string? RenkIfadesi = null);

/// <summary>
/// Kodla oluşturulan, tablo biçimli ortak rapor şablonu (XtraReports).
/// Başlık, dönem ve özet kutuları; yeşil sütun başlıkları; isteğe bağlı gruplama ve ara toplamlar;
/// sayfa numaralı alt bilgi içerir. Bakım, hasat ve stok raporları bu şablondan üretilir.
/// </summary>
internal sealed class TabloRaporu : XtraReport
{
    private const float SatirYuksekligi = 22f;
    private const string YaziFontu = "Segoe UI";

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly IReadOnlyList<RaporSutunu> _sutunlar;
    private readonly float _genislik;

    public TabloRaporu(
        string baslik,
        string aciklama,
        RaporDonemi? donem,
        IReadOnlyList<RaporSutunu> sutunlar,
        IList veri,
        IEnumerable<(string Etiket, string Deger)> ozet,
        bool yatay = false,
        string? grupAlani = null)
    {
        _sutunlar = sutunlar;

        DisplayName = baslik; // dışa aktarılan dosyanın varsayılan adı
        PaperKind = DXPaperKind.A4;
        Landscape = yatay;
        Margins = new DXMargins(40, 40, 40, 40);
        Font = new DXFont(YaziFontu, 8.5f);
        ForeColor = YesilTema.Yazi;
        DataSource = veri;
        _genislik = PageWidth - Margins.Left - Margins.Right;

        StyleSheet.Add(new XRControlStyle { Name = "CiftSatir", BackColor = Color.FromArgb(0xF6, 0xFA, 0xF6) });

        var raporBasi = RaporBasiOlustur(baslik, aciklama, donem, ozet, veri.Count == 0);
        var sayfaBasi = new PageHeaderBand { HeightF = SatirYuksekligi + 2 };
        sayfaBasi.Controls.Add(BaslikSatiri());

        var detay = new DetailBand { HeightF = SatirYuksekligi };
        detay.Controls.Add(VeriSatiri());

        Bands.AddRange([
            new TopMarginBand { HeightF = 40 },
            raporBasi,
            sayfaBasi,
            detay,
            RaporSonuOlustur(),
            SayfaSonuOlustur(baslik),
            new BottomMarginBand { HeightF = 40 }
        ]);

        if (grupAlani is not null)
            GrupEkle(grupAlani);
    }

    // ------------------------------------------------------------------ Bantlar

    private ReportHeaderBand RaporBasiOlustur(string baslik, string aciklama, RaporDonemi? donem,
        IEnumerable<(string Etiket, string Deger)> ozet, bool bos)
    {
        var bant = new ReportHeaderBand();
        float y = 0;

        bant.Controls.Add(Etiket("SERA TAKİP SİSTEMİ", 0, y, _genislik / 2, 16, 7.5f, DXFontStyle.Bold, YesilTema.Ana));
        bant.Controls.Add(Etiket($"Oluşturulma: {DateTime.Now.ToString("d MMMM yyyy HH:mm", Turkce)}",
            _genislik / 2, y, _genislik / 2, 16, 7.5f, DXFontStyle.Regular, YesilTema.SolukYazi, TextAlignment.MiddleRight));
        y += 18;

        bant.Controls.Add(Etiket(baslik, 0, y, _genislik, 30, 17f, DXFontStyle.Bold, YesilTema.Koyu));
        y += 32;

        string alt = donem is null ? aciklama : $"{aciklama} · Dönem: {DonemMetni(donem)}";
        bant.Controls.Add(Etiket(alt, 0, y, _genislik, 18, 9f, DXFontStyle.Regular, YesilTema.SolukYazi));
        y += 26;

        // Özet kutuları: "Toplam kayıt 120", "Geciken 11" ...
        float x = 0;
        foreach (var (etiket, deger) in ozet)
        {
            float w = Math.Max(90, (etiket.Length + deger.Length) * 6.2f + 24);
            var kutu = new XRPanel
            {
                LocationF = new PointF(x, y),
                SizeF = new SizeF(w, 38),
                BackColor = YesilTema.CokAcik,
                Borders = BorderSide.None
            };
            kutu.Controls.Add(Etiket(etiket, 8, 3, w - 16, 14, 7.5f, DXFontStyle.Regular, YesilTema.SolukYazi));
            kutu.Controls.Add(Etiket(deger, 8, 16, w - 16, 20, 11f, DXFontStyle.Bold, YesilTema.Koyu));
            bant.Controls.Add(kutu);
            x += w + 8;
        }

        if (x > 0)
            y += 50;

        if (bos)
        {
            bant.Controls.Add(Etiket("Seçilen dönemde bu rapora girecek kayıt bulunmuyor.", 0, y, _genislik, 24, 10f,
                DXFontStyle.Italic, YesilTema.SolukYazi));
            y += 30;
        }

        bant.HeightF = y + 4;
        return bant;
    }

    private XRTable BaslikSatiri()
    {
        var tablo = Tablo(0);
        var satir = new XRTableRow();
        foreach (var sutun in _sutunlar)
        {
            var hucre = Hucre(sutun);
            hucre.Text = sutun.Baslik;
            hucre.BackColor = YesilTema.Ana;
            hucre.ForeColor = Color.White;
            hucre.Font = new DXFont(YaziFontu, 8.5f, DXFontStyle.Bold);
            hucre.Borders = BorderSide.None;
            satir.Cells.Add(hucre);
        }

        return TabloyuBitir(tablo, satir);
    }

    private XRTable VeriSatiri()
    {
        var tablo = Tablo(0);
        tablo.EvenStyleName = "CiftSatir";
        var satir = new XRTableRow();
        foreach (var sutun in _sutunlar)
        {
            var hucre = Hucre(sutun);
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{sutun.Alan}]"));
            if (sutun.RenkIfadesi is not null)
                hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "ForeColor", sutun.RenkIfadesi));
            if (sutun.Bicim is not null)
                hucre.TextFormatString = sutun.Bicim;
            satir.Cells.Add(hucre);
        }

        return TabloyuBitir(tablo, satir);
    }

    /// <summary>Verilen alana göre gruplar: grup başlığında adı ve kayıt sayısı, grup sonunda ara toplamlar.</summary>
    private void GrupEkle(string grupAlani)
    {
        // Grup başlığı sayfa sonunda tek başına kalmaz: ilk satırıyla aynı sayfaya geçer.
        var grupBasi = new GroupHeaderBand { HeightF = 30, RepeatEveryPage = true, GroupUnion = GroupUnion.WithFirstDetail };
        grupBasi.GroupFields.Add(new GroupField(grupAlani, XRColumnSortOrder.Ascending));

        var serit = new XRLabel { LocationF = new PointF(0, 8), SizeF = new SizeF(4, 18), BackColor = YesilTema.Ana, Borders = BorderSide.None };
        var ad = Etiket(string.Empty, 10, 6, _genislik * 0.6f, 22, 10.5f, DXFontStyle.Bold, YesilTema.Koyu);
        ad.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{grupAlani}]"));
        var sayi = Etiket(string.Empty, _genislik * 0.6f, 6, _genislik * 0.4f, 22, 8.5f, DXFontStyle.Regular, YesilTema.SolukYazi, TextAlignment.MiddleRight);
        sayi.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"sumCount([{grupAlani}])"));
        sayi.Summary = new XRSummary(SummaryRunning.Group);
        sayi.TextFormatString = "{0} kayıt";
        grupBasi.Controls.AddRange([serit, ad, sayi]);
        Bands.Add(grupBasi);

        if (_sutunlar.Any(s => s.Toplanir))
        {
            var grupSonu = new GroupFooterBand { HeightF = SatirYuksekligi + 8 };
            grupSonu.Controls.Add(ToplamSatiri("Ara toplam", SummaryRunning.Group, YesilTema.CokAcik));
            Bands.Add(grupSonu);
        }
    }

    private ReportFooterBand RaporSonuOlustur()
    {
        var bant = new ReportFooterBand { HeightF = SatirYuksekligi + 30 };
        if (_sutunlar.Any(s => s.Toplanir))
        {
            var toplam = ToplamSatiri("Genel toplam", SummaryRunning.Report, YesilTema.Acik);
            toplam.LocationF = new PointF(0, 8);
            bant.Controls.Add(toplam);
        }
        else
        {
            var sayi = Etiket(string.Empty, 0, 8, _genislik, 20, 9f, DXFontStyle.Bold, YesilTema.Koyu, TextAlignment.MiddleRight);
            sayi.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"sumCount([{_sutunlar[0].Alan}])"));
            sayi.Summary = new XRSummary(SummaryRunning.Report);
            sayi.TextFormatString = "Toplam {0} kayıt";
            bant.Controls.Add(sayi);
        }

        return bant;
    }

    private PageFooterBand SayfaSonuOlustur(string baslik)
    {
        var bant = new PageFooterBand { HeightF = 28 };
        var cizgi = new XRLine { LocationF = new PointF(0, 4), SizeF = new SizeF(_genislik, 2), ForeColor = YesilTema.Cizgi };
        var ad = Etiket($"Sera Takip Sistemi · {baslik}", 0, 8, _genislik / 2, 18, 7.5f, DXFontStyle.Regular, YesilTema.SolukYazi);
        var sayfa = new XRPageInfo
        {
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            LocationF = new PointF(_genislik / 2, 8),
            SizeF = new SizeF(_genislik / 2, 18),
            Font = new DXFont(YaziFontu, 7.5f),
            ForeColor = YesilTema.SolukYazi,
            TextAlignment = TextAlignment.MiddleRight
        };
        bant.Controls.AddRange([cizgi, ad, sayfa]);
        return bant;
    }

    /// <summary>Toplanır sütunların altına toplamlarını, ilk sütuna etiketi yazan satır.</summary>
    private XRTable ToplamSatiri(string etiket, SummaryRunning kapsam, Color zemin)
    {
        var tablo = Tablo(0);
        var satir = new XRTableRow();
        for (int i = 0; i < _sutunlar.Count; i++)
        {
            var sutun = _sutunlar[i];
            var hucre = Hucre(sutun);
            hucre.BackColor = zemin;
            hucre.Font = new DXFont(YaziFontu, 8.5f, DXFontStyle.Bold);
            hucre.Borders = BorderSide.None;
            if (i == 0)
            {
                hucre.Text = etiket;
            }
            else if (sutun.Toplanir)
            {
                hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"sumSum([{sutun.Alan}])"));
                hucre.Summary = new XRSummary(kapsam);
                hucre.TextFormatString = sutun.Bicim ?? "{0}";
            }

            satir.Cells.Add(hucre);
        }

        return TabloyuBitir(tablo, satir);
    }

    // ------------------------------------------------------------------ Yardımcılar

    private XRTable Tablo(float y) => new()
    {
        LocationF = new PointF(0, y),
        SizeF = new SizeF(_genislik, SatirYuksekligi),
        Borders = BorderSide.None
    };

    private XRTable TabloyuBitir(XRTable tablo, XRTableRow satir)
    {
        tablo.BeginInit();
        tablo.Rows.Add(satir);
        float toplamOran = _sutunlar.Sum(s => s.Oran);
        for (int i = 0; i < _sutunlar.Count; i++)
            satir.Cells[i].WidthF = _genislik * _sutunlar[i].Oran / toplamOran;
        tablo.EndInit();
        return tablo;
    }

    private static XRTableCell Hucre(RaporSutunu sutun) => new()
    {
        Padding = new PaddingInfo(5, 5, 2, 2),
        TextAlignment = sutun.SagaYasli ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft,
        Borders = BorderSide.Bottom,
        BorderColor = YesilTema.Cizgi,
        BorderWidth = 1,
        WordWrap = false
    };

    private static XRLabel Etiket(string metin, float x, float y, float w, float h, float punto, DXFontStyle stil, Color renk,
        TextAlignment hiza = TextAlignment.MiddleLeft) => new()
    {
        Text = metin,
        LocationF = new PointF(x, y),
        SizeF = new SizeF(w, h),
        Font = new DXFont(YaziFontu, punto, stil),
        ForeColor = renk,
        TextAlignment = hiza,
        Padding = new PaddingInfo(0, hiza == TextAlignment.MiddleRight ? 3 : 0, 0, 0),
        Borders = BorderSide.None,
        WordWrap = false
    };

    public static string DonemMetni(RaporDonemi donem) => donem.Baslangic.Year == donem.Bitis.Year
        ? $"{donem.Baslangic.ToString("d MMMM", Turkce)} – {donem.Bitis.ToString("d MMMM yyyy", Turkce)}"
        : $"{donem.Baslangic.ToString("d MMMM yyyy", Turkce)} – {donem.Bitis.ToString("d MMMM yyyy", Turkce)}";
}
