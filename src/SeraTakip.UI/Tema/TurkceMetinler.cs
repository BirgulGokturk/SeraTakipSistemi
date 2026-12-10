using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;
using DevExpress.XtraScheduler.Localization;

namespace SeraTakip.UI.Tema;

/// <summary>
/// DevExpress kontrollerinin kendi metinlerini (mesaj kutusu düğmeleri, tablo menüleri vb.) Türkçeleştirir.
/// </summary>
internal static class TurkceMetinler
{
    public static void Uygula()
    {
        Localizer.Active = new EditorMetinleri();
        GridLocalizer.Active = new TabloMetinleri();
        SchedulerLocalizer.Active = new TakvimMetinleri();
        PreviewLocalizer.Active = new OnizlemeMetinleri();
    }

    /// <summary>Rapor önizleme penceresinde en çok görülen düğme ve grup adları.</summary>
    private sealed class OnizlemeMetinleri : PreviewLocalizer
    {
        public override string GetLocalizedString(PreviewStringId id) => id switch
        {
            PreviewStringId.PreviewForm_Caption => "Rapor önizleme",
            PreviewStringId.RibbonPreview_PageText => "Baskı önizleme",
            PreviewStringId.RibbonPreview_PageGroup_Print => "Yazdır",
            PreviewStringId.RibbonPreview_PageGroup_PageSetup => "Sayfa düzeni",
            PreviewStringId.RibbonPreview_PageGroup_Navigation => "Gezinme",
            PreviewStringId.RibbonPreview_PageGroup_Zoom => "Yakınlaştırma",
            PreviewStringId.RibbonPreview_PageGroup_Background => "Sayfa arka planı",
            PreviewStringId.RibbonPreview_PageGroup_Export => "Dışa aktar",
            PreviewStringId.RibbonPreview_PageGroup_Document => "Belge",
            PreviewStringId.RibbonPreview_PageGroup_Close => "Kapat",
            PreviewStringId.RibbonPreview_Print_Caption => "Yazdır",
            PreviewStringId.RibbonPreview_PrintDirect_Caption => "Hızlı yazdır",
            PreviewStringId.RibbonPreview_PageSetup_Caption => "Özel kenar boşlukları...",
            PreviewStringId.RibbonPreview_PageOrientation_Caption => "Yönlendirme",
            PreviewStringId.RibbonPreview_PageMargins_Caption => "Kenar boşlukları",
            PreviewStringId.RibbonPreview_PaperSize_Caption => "Kâğıt boyutu",
            PreviewStringId.RibbonPreview_Scale_Caption => "Ölçek",
            PreviewStringId.RibbonPreview_EditPageHF_Caption => "Üst/alt bilgi",
            PreviewStringId.RibbonPreview_Find_Caption => "Bul",
            PreviewStringId.RibbonPreview_DocumentMap_Caption => "Yer imleri",
            PreviewStringId.RibbonPreview_Parameters_Caption => "Parametreler",
            PreviewStringId.RibbonPreview_Thumbnails_Caption => "Küçük resimler",
            PreviewStringId.RibbonPreview_Customize_Caption => "Seçenekler",
            PreviewStringId.RibbonPreview_Open_Caption => "Aç",
            PreviewStringId.RibbonPreview_Save_Caption => "Kaydet",
            PreviewStringId.RibbonPreview_ShowFirstPage_Caption => "İlk sayfa",
            PreviewStringId.RibbonPreview_ShowPrevPage_Caption => "Önceki sayfa",
            PreviewStringId.RibbonPreview_ShowNextPage_Caption => "Sonraki sayfa",
            PreviewStringId.RibbonPreview_ShowLastPage_Caption => "Son sayfa",
            PreviewStringId.RibbonPreview_Pointer_Caption => "İşaretçi",
            PreviewStringId.RibbonPreview_HandTool_Caption => "El aracı",
            PreviewStringId.RibbonPreview_Magnifier_Caption => "Büyüteç",
            PreviewStringId.RibbonPreview_MultiplePages_Caption => "Çoklu sayfa",
            PreviewStringId.RibbonPreview_ZoomOut_Caption => "Uzaklaştır",
            PreviewStringId.RibbonPreview_ZoomIn_Caption => "Yakınlaştır",
            PreviewStringId.RibbonPreview_Zoom_Caption => "Yakınlaştır",
            PreviewStringId.RibbonPreview_FillBackground_Caption => "Sayfa rengi",
            PreviewStringId.RibbonPreview_Watermark_Caption => "Filigran",
            PreviewStringId.RibbonPreview_ExportFile_Caption => "Dışa aktar",
            PreviewStringId.RibbonPreview_SendFile_Caption => "E-postayla gönder",
            PreviewStringId.RibbonPreview_ClosePreview_Caption => "Önizlemeyi kapat",
            PreviewStringId.RibbonPreview_ExportPdf_Caption or PreviewStringId.RibbonPreview_SendPdf_Caption => "PDF dosyası",
            PreviewStringId.RibbonPreview_ExportXlsx_Caption or PreviewStringId.RibbonPreview_SendXlsx_Caption => "Excel (XLSX) dosyası",
            PreviewStringId.RibbonPreview_ExportDocx_Caption or PreviewStringId.RibbonPreview_SendDocx_Caption => "Word (DOCX) dosyası",
            PreviewStringId.RibbonPreview_ExportGraphic_Caption or PreviewStringId.RibbonPreview_SendGraphic_Caption => "Resim dosyası",
            PreviewStringId.RibbonPreview_ExportCsv_Caption or PreviewStringId.RibbonPreview_SendCsv_Caption => "CSV dosyası",
            PreviewStringId.RibbonPreview_ExportTxt_Caption or PreviewStringId.RibbonPreview_SendTxt_Caption => "Metin dosyası",
            PreviewStringId.RibbonPreview_GalleryItem_PageOrientationPortrait_Caption => "Dikey",
            PreviewStringId.RibbonPreview_GalleryItem_PageOrientationLandscape_Caption => "Yatay",
            PreviewStringId.RibbonPreview_GalleryItem_PageMarginsNormal_Caption => "Normal",
            PreviewStringId.RibbonPreview_GalleryItem_PageMarginsNarrow_Caption => "Dar",
            PreviewStringId.RibbonPreview_GalleryItem_PageMarginsModerate_Caption => "Orta",
            PreviewStringId.RibbonPreview_GalleryItem_PageMarginsWide_Caption => "Geniş",
            PreviewStringId.SB_PageOfPages => "Sayfa {0} / {1}",
            PreviewStringId.SB_PageInfo => "{0} / {1}",
            PreviewStringId.SB_ZoomFactor => "Yakınlaştırma: ",
            PreviewStringId.SB_PageNone => "Sayfa yok",
            PreviewStringId.SB_TTip_Stop => "Durdur",
            PreviewStringId.SB_PageOfPagesHint => "Belgedeki sayfa numarası. Belirli bir sayfaya gitmek için tıklayın.",
            PreviewStringId.RibbonPreview_HighlightEditingFields_Caption => "Düzenlenebilir alanlar",
            PreviewStringId.Msg_OpenFileQuestionCaption => "Dışa aktar",
            _ => base.GetLocalizedString(id)
        };
    }

    private sealed class TakvimMetinleri : SchedulerLocalizer
    {
        public override string GetLocalizedString(SchedulerStringId id) => id switch
        {
            SchedulerStringId.Caption_AllDay => "Tüm gün",
            SchedulerStringId.FlyoutCaption_Start => "Tarih:",
            SchedulerStringId.FlyoutCaption_End => "Bitiş:",
            SchedulerStringId.FlyoutCaption_Location => "Sera:",
            SchedulerStringId.FlyoutCaption_Reminder => "Hatırlatma:",
            SchedulerStringId.PrintMoreItemsMsg => "Diğer kayıtlar...",
            SchedulerStringId.DateNavigationBarCaption_Today => "Bugün",
            SchedulerStringId.MenuCmd_GotoToday => "Bugüne git",
            _ => base.GetLocalizedString(id)
        };
    }

    private sealed class EditorMetinleri : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxOkButtonText or StringId.OK => "Tamam",
            StringId.XtraMessageBoxCancelButtonText or StringId.Cancel => "Vazgeç",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.XtraMessageBoxAbortButtonText => "Durdur",
            StringId.XtraMessageBoxRetryButtonText => "Yeniden dene",
            StringId.XtraMessageBoxIgnoreButtonText => "Yoksay",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            StringId.TextEditMenuUndo => "Geri al",
            StringId.TextEditMenuCut => "Kes",
            StringId.TextEditMenuCopy => "Kopyala",
            StringId.TextEditMenuPaste => "Yapıştır",
            StringId.TextEditMenuDelete => "Sil",
            StringId.TextEditMenuSelectAll => "Tümünü seç",
            StringId.SearchControlNullValuePrompt => "Ara...",
            StringId.LookUpEditValueIsNull => string.Empty,
            StringId.FilterShowAll => "(Tümü)",
            _ => base.GetLocalizedString(id)
        };
    }

    private sealed class TabloMetinleri : GridLocalizer
    {
        public override string GetLocalizedString(GridStringId id) => id switch
        {
            GridStringId.MenuColumnSortAscending => "Artan sırala",
            GridStringId.MenuColumnSortDescending => "Azalan sırala",
            GridStringId.MenuColumnClearSorting => "Sıralamayı kaldır",
            GridStringId.MenuColumnClearAllSorting => "Tüm sıralamaları kaldır",
            GridStringId.MenuColumnGroup => "Bu sütuna göre grupla",
            GridStringId.MenuColumnUnGroup => "Gruplamayı kaldır",
            GridStringId.MenuColumnGroupBox => "Gruplama alanını göster",
            GridStringId.MenuColumnRemoveColumn => "Sütunu gizle",
            GridStringId.MenuColumnShowColumn => "Sütunu göster",
            GridStringId.MenuColumnColumnCustomization => "Sütun seçici",
            GridStringId.MenuColumnBestFit => "Genişliği içeriğe uydur",
            GridStringId.MenuColumnBestFitAllColumns => "Tüm sütunları içeriğe uydur",
            GridStringId.MenuColumnFilterEditor => "Filtre düzenleyici",
            GridStringId.MenuColumnClearFilter => "Filtreyi temizle",
            GridStringId.MenuColumnAutoFilterRowShow => "Filtre satırını göster",
            GridStringId.MenuColumnAutoFilterRowHide => "Filtre satırını gizle",
            GridStringId.MenuColumnFindFilterShow => "Arama panelini göster",
            GridStringId.MenuColumnFindFilterHide => "Arama panelini gizle",
            GridStringId.MenuColumnConditionalFormatting => "Koşullu biçimlendirme",
            GridStringId.MenuColumnExpressionEditor => "İfade düzenleyici",
            GridStringId.MenuFooterSum => "Toplam",
            GridStringId.MenuFooterMin => "En küçük",
            GridStringId.MenuFooterMax => "En büyük",
            GridStringId.MenuFooterCount => "Sayı",
            GridStringId.MenuFooterAverage => "Ortalama",
            GridStringId.MenuFooterNone => "Yok",
            GridStringId.GridGroupPanelText => "Gruplamak için bir sütun başlığını buraya sürükleyin",
            GridStringId.FindControlFindButton => "Bul",
            GridStringId.FindControlClearButton => "Temizle",
            GridStringId.PopupFilterAll => "(Tümü)",
            GridStringId.PopupFilterBlanks => "(Boş)",
            GridStringId.PopupFilterNonBlanks => "(Boş olmayan)",
            GridStringId.PopupFilterCustom => "(Özel)",
            _ => base.GetLocalizedString(id)
        };
    }
}
