using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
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
