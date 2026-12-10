using System.ComponentModel.DataAnnotations;
using System.Reflection;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Kontroller;

/// <summary>
/// Uygulamadaki tüm tabloların aynı görünmesi için ortak ayarlar.
/// </summary>
internal static class Tablolar
{
    /// <summary>Salt okunur, sade görünümlü bir tablo oluşturur.</summary>
    public static (GridControl Tablo, GridView Gorunum) Olustur(string bosMetin, string? bosAciklama = null)
    {
        var tablo = new GridControl { Dock = DockStyle.Fill };
        var gorunum = new GridView(tablo);
        tablo.MainView = gorunum;
        tablo.ViewCollection.Add(gorunum);

        gorunum.BorderStyle = BorderStyles.NoBorder;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsView.ColumnAutoWidth = true;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.OptionsSelection.EnableAppearanceHideSelection = false;
        gorunum.OptionsFind.HighlightFindResults = true;
        gorunum.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        gorunum.RowHeight = Px(34);
        gorunum.ColumnPanelRowHeight = Px(34);
        gorunum.Appearance.HeaderPanel.Font = new Font("Segoe UI Semibold", 9f);
        gorunum.Appearance.HeaderPanel.ForeColor = YesilTema.SolukYazi;

        gorunum.CustomDrawEmptyForeground += (_, e) =>
        {
            var alan = e.Bounds;
            alan.Height = Math.Min(alan.Height, Px(160));
            using var kalin = new Font("Segoe UI Semibold", 10.5f);
            using var ince = new Font("Segoe UI", 9.25f);
            var ust = new Rectangle(alan.X, alan.Y + alan.Height / 2 - Px(22), alan.Width, Px(24));
            TextRenderer.DrawText(e.Cache.Graphics, bosMetin, kalin, ust, YesilTema.SolukYazi,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            if (bosAciklama is not null)
            {
                var alt = new Rectangle(alan.X, ust.Bottom + Px(2), alan.Width, Px(22));
                TextRenderer.DrawText(e.Cache.Graphics, bosAciklama, ince, alt, YesilTema.SolukYazi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            e.Handled = true;
        };

        return (tablo, gorunum);
    }

    /// <summary>
    /// Sütun genişliklerini içeriğe göre ayarlar (toplam genişlik tabloya sığdırılır).
    /// Tablo henüz görünmüyorsa ilk göründüğünde yapılır.
    /// </summary>
    public static void SutunlariSigdir(GridView gorunum)
    {
        var tablo = gorunum.GridControl;
        if (tablo.Visible && tablo.IsHandleCreated)
        {
            gorunum.BestFitColumns();
            return;
        }

        void Gorundugunde(object? sender, EventArgs e)
        {
            if (!tablo.Visible)
                return;
            tablo.VisibleChanged -= Gorundugunde;
            gorunum.BestFitColumns();
        }

        tablo.VisibleChanged += Gorundugunde;
    }

    /// <summary>
    /// Sütun ekler. Başlık verilmezse özelliğin [Display(Name)] değeri kullanılır.
    /// İç içe alanlar ("Ekim.Sera.Ad") desteklenir.
    /// </summary>
    public static GridColumn KolonEkle(GridView gorunum, Type kayitTipi, string alan, string? baslik = null, int? genislik = null)
    {
        var ozellik = OzellikBul(kayitTipi, alan);
        var kolon = gorunum.Columns.AddVisible(alan, baslik ?? BaslikBul(ozellik) ?? alan);
        kolon.OptionsColumn.AllowEdit = false;

        if (genislik is int g)
        {
            kolon.Width = Px(g);
            kolon.MinWidth = Px(Math.Min(g, 60));
        }

        if (ozellik is not null)
            Bicimle(kolon, ozellik.PropertyType, alan);

        return kolon;
    }

    /// <summary>Tarih, ondalık sayı ve ilişkili nesne sütunlarına uygun gösterim biçimini verir.</summary>
    public static void Bicimle(GridColumn kolon, Type tip, string alan)
    {
        tip = Nullable.GetUnderlyingType(tip) ?? tip;

        if (tip == typeof(DateTime))
        {
            kolon.DisplayFormat.FormatType = FormatType.DateTime;
            kolon.DisplayFormat.FormatString = alan.Contains("Zaman") ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy";
        }
        else if (tip == typeof(decimal) || tip == typeof(double))
        {
            kolon.DisplayFormat.FormatType = FormatType.Numeric;
            kolon.DisplayFormat.FormatString = "#,##0.##";
            kolon.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
        }
        else if (tip == typeof(int))
        {
            kolon.DisplayFormat.FormatType = FormatType.Numeric;
            kolon.DisplayFormat.FormatString = "#,##0";
            kolon.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
        }
        else if (tip.IsClass && tip != typeof(string))
        {
            // İlişkili nesneler ToString() metniyle gösterilir; sıralama ve filtre de bu metne göre yapılır.
            kolon.SortMode = ColumnSortMode.DisplayText;
            kolon.FilterMode = ColumnFilterMode.DisplayText;
        }
    }

    public static PropertyInfo? OzellikBul(Type tip, string alan)
    {
        PropertyInfo? ozellik = null;
        foreach (var parca in alan.Split('.'))
        {
            ozellik = tip.GetProperty(parca);
            if (ozellik is null)
                return null;
            tip = ozellik.PropertyType;
        }

        return ozellik;
    }

    private static string? BaslikBul(PropertyInfo? ozellik) => ozellik?.GetCustomAttribute<DisplayAttribute>()?.GetName();
}
