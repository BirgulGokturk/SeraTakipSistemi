using System.Collections;
using DevExpress.LookAndFeel;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SeraTakip.Business.Services;
using SeraTakip.Entities.Concrete;

namespace SeraTakip.UI.Forms;

/// <summary>
/// Ana pencere. 1. hafta için kayıtları listeleyen bir iskelet;
/// ekleme, güncelleme ve silme ekranları 2. haftada eklenecek.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private Func<IList>? _aktifListeYukleyici;
    private string _aktifBaslik = string.Empty;

    public AnaForm()
    {
        InitializeComponent();
        lblVeritabani.Caption = $"Veritabanı: {VeritabaniServisi.DosyaYolu}";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ListeyiGoster("Seralar", () => new KayitServisi<Sera>().Listele());
    }

    private void ListeyiGoster<T>(string baslik, Func<List<T>> yukleyici)
    {
        _aktifBaslik = baslik;
        _aktifListeYukleyici = () => yukleyici();
        ListeyiYenile();
    }

    private void ListeyiYenile()
    {
        if (_aktifListeYukleyici is null)
            return;

        try
        {
            UseWaitCursor = true;
            IList liste = _aktifListeYukleyici();

            gridView.BeginUpdate();
            try
            {
                gridView.Columns.Clear();
                gridControl.DataSource = liste;
                gridView.PopulateColumns();
                KolonlariDuzenle();
            }
            finally
            {
                gridView.EndUpdate();
            }

            gridView.BestFitColumns();
            Text = $"{_aktifBaslik} – Sera Ekim ve Bakım Takip Sistemi";
            lblKayitSayisi.Caption = $"{_aktifBaslik}: {liste.Count} kayıt";
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(this, $"Liste yüklenemedi:{Environment.NewLine}{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void KolonlariDuzenle()
    {
        foreach (GridColumn kolon in gridView.Columns)
        {
            var tip = Nullable.GetUnderlyingType(kolon.ColumnType) ?? kolon.ColumnType;

            // İlişkili nesneler (ör. Sera) ToString() metniyle gösterilir;
            // sıralama ve filtreleme de bu metne göre yapılır.
            if (tip.IsClass && tip != typeof(string))
            {
                kolon.SortMode = ColumnSortMode.DisplayText;
                kolon.FilterMode = ColumnFilterMode.DisplayText;
            }

            if (tip == typeof(DateTime))
            {
                kolon.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                kolon.DisplayFormat.FormatString = kolon.FieldName.Contains("Zaman") ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy";
            }
        }
    }

    // Gecikmiş bakımlar ve kritik stoktaki malzemeler kırmızı gösterilir.
    private void gridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (e.RowHandle < 0)
            return;

        var satir = gridView.GetRow(e.RowHandle);
        if (satir is BakimKaydi { GecikmisMi: true } or Malzeme { StokKritikMi: true })
        {
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            e.HighPriority = true;
        }
    }

    private void btnSeralar_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Seralar", () => new KayitServisi<Sera>().Listele());

    private void btnBitkiTurleri_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Bitki türleri", () => new KayitServisi<BitkiTuru>().Listele());

    private void btnEkimler_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Ekimler", () => new EkimServisi().Listele());

    private void btnHasatlar_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Hasatlar", () => new HasatServisi().Listele());

    private void btnBakimKayitlari_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Bakım kayıtları", () => new BakimKaydiServisi().Listele());

    private void btnBakimTurleri_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Bakım türleri", () => new KayitServisi<BakimTuru>().Listele());

    private void btnOrtamOlcumleri_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Ortam ölçümleri", () => new OrtamOlcumuServisi().Listele());

    private void btnPersonel_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Personel", () => new KayitServisi<Personel>().Listele());

    private void btnMalzemeler_ItemClick(object sender, ItemClickEventArgs e)
        => ListeyiGoster("Malzemeler", () => new KayitServisi<Malzeme>().Listele());

    private void btnYenile_ItemClick(object sender, ItemClickEventArgs e) => ListeyiYenile();
}
