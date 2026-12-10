using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;

namespace SeraTakip.UI.Moduller.Alanlar;

/// <summary>Açılır listelerde gösterilen seçenek.</summary>
internal sealed record SecimOgesi(int Id, string Metin);

/// <summary>
/// Formdaki bir alanın tanımı. Her alan türü (metin, sayı, tarih, seçim...) kendi düzenleyicisini (editor)
/// oluşturur ve değeri okuma/yazma biçimini bilir. Form, alanların türünü bilmeden hepsini aynı şekilde kullanır (çok biçimlilik).
/// </summary>
internal abstract class AlanTanimi
{
    protected AlanTanimi(string ozellik, string etiket, string grup)
    {
        Ozellik = ozellik;
        Etiket = etiket;
        Grup = grup;
    }

    /// <summary>Kayıttaki özelliğin adı (ör. "AlanM2").</summary>
    public string Ozellik { get; }

    public string Etiket { get; }

    /// <summary>Formda içinde gösterileceği bölümün adı (ör. "Genel bilgiler").</summary>
    public string Grup { get; }

    public bool Zorunlu { get; init; }

    /// <summary>Alan boşken içinde soluk renkle gösterilen örnek.</summary>
    public string? Ornek { get; init; }

    /// <summary>Alanın altında gösterilen kısa açıklama.</summary>
    public string? Ipucu { get; init; }

    /// <summary>true ise bir önceki alanın sağına yerleşir (ör. en düşük / en yüksek sıcaklık).</summary>
    public bool YaninaEkle { get; init; }

    /// <summary>Formdaki yüksekliği (yalnızca çok satırlı alanlar için).</summary>
    public virtual int? Yukseklik => null;

    public BaseEdit Olustur()
    {
        var editor = EditorOlustur();
        if (editor is TextEdit metinKutusu && Ornek is not null)
        {
            metinKutusu.Properties.NullValuePrompt = Ornek;
            metinKutusu.Properties.NullValuePromptShowForEmptyValue = true;
        }

        if (Ipucu is not null)
            editor.ToolTip = Ipucu;

        return editor;
    }

    protected abstract BaseEdit EditorOlustur();

    /// <summary>Açılır listelerin seçeneklerini veritabanından yeniden yükler.</summary>
    public virtual void SecenekleriYukle(BaseEdit editor)
    {
    }

    public virtual object? DegerOku(BaseEdit editor) => editor.EditValue is DBNull ? null : editor.EditValue;

    public virtual void DegerYaz(BaseEdit editor, object? deger) => editor.EditValue = deger;
}

internal sealed class MetinAlani(string ozellik, string etiket, string grup, int enFazlaUzunluk) : AlanTanimi(ozellik, etiket, grup)
{
    protected override BaseEdit EditorOlustur()
    {
        var editor = new TextEdit();
        editor.Properties.MaxLength = enFazlaUzunluk;
        return editor;
    }

    public override object? DegerOku(BaseEdit editor)
    {
        string? metin = editor.EditValue?.ToString()?.Trim();
        return string.IsNullOrEmpty(metin) ? null : metin;
    }
}

internal sealed class NotAlani(string ozellik, string etiket, string grup, int enFazlaUzunluk) : AlanTanimi(ozellik, etiket, grup)
{
    /// <summary>Not kutusunun yüksekliği (piksel, ölçeklenmeden önce).</summary>
    public int KutuYuksekligi { get; init; } = 84;

    public override int? Yukseklik => KutuYuksekligi;

    protected override BaseEdit EditorOlustur()
    {
        var editor = new MemoEdit();
        editor.Properties.MaxLength = enFazlaUzunluk;
        editor.Properties.ScrollBars = ScrollBars.Vertical;
        return editor;
    }

    public override object? DegerOku(BaseEdit editor)
    {
        string? metin = editor.EditValue?.ToString()?.Trim();
        return string.IsNullOrEmpty(metin) ? null : metin;
    }
}

internal sealed class SayiAlani(string ozellik, string etiket, string grup, decimal enAz, decimal enCok, int ondalik = 0)
    : AlanTanimi(ozellik, etiket, grup)
{
    /// <summary>true ise alan boş bırakılabilir (ör. toprak nemi).</summary>
    public bool BosOlabilir { get; init; }

    protected override BaseEdit EditorOlustur()
    {
        var editor = new SpinEdit();
        editor.Properties.MinValue = enAz;
        editor.Properties.MaxValue = enCok;
        editor.Properties.IsFloatValue = ondalik > 0;
        editor.Properties.Increment = ondalik > 0 ? 0.5m : 1m;
        string bicim = ondalik > 0 ? "#,##0." + new string('#', ondalik) : "#,##0";
        editor.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        editor.Properties.DisplayFormat.FormatString = bicim;
        editor.Properties.EditFormat.FormatType = FormatType.Numeric;
        editor.Properties.EditFormat.FormatString = bicim;
        editor.Properties.AllowNullInput = BosOlabilir ? DefaultBoolean.True : DefaultBoolean.False;
        return editor;
    }

    public override void DegerYaz(BaseEdit editor, object? deger) =>
        editor.EditValue = deger is null ? (BosOlabilir ? null : 0m) : Convert.ToDecimal(deger, CultureInfo.CurrentCulture);
}

internal sealed class TarihAlani(string ozellik, string etiket, string grup, bool saatli = false) : AlanTanimi(ozellik, etiket, grup)
{
    public bool BosOlabilir { get; init; }

    protected override BaseEdit EditorOlustur()
    {
        var editor = new DateEdit();
        string bicim = saatli ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy";
        editor.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        editor.Properties.DisplayFormat.FormatString = bicim;
        editor.Properties.EditFormat.FormatType = FormatType.DateTime;
        editor.Properties.EditFormat.FormatString = bicim;
        editor.Properties.MaskSettings.UseMaskAsDisplayFormat = true;
        editor.Properties.EditMask = bicim;
        editor.Properties.CalendarTimeEditing = saatli ? DefaultBoolean.True : DefaultBoolean.False;
        editor.Properties.AllowNullInput = BosOlabilir ? DefaultBoolean.True : DefaultBoolean.False;
        editor.Properties.ShowClear = BosOlabilir;
        return editor;
    }
}

/// <summary>Enum değerleri için açılır liste; seçenekler [Display(Name)] adlarıyla gösterilir.</summary>
internal sealed class SecimAlani<TEnum>(string ozellik, string etiket, string grup) : AlanTanimi(ozellik, etiket, grup)
    where TEnum : struct, Enum
{
    protected override BaseEdit EditorOlustur()
    {
        var editor = new ImageComboBoxEdit();
        foreach (var deger in Enum.GetValues<TEnum>())
            editor.Properties.Items.Add(new ImageComboBoxItem(EnumMetni.Al(deger), deger));
        editor.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        return editor;
    }
}

/// <summary>Başka bir tablodan kayıt seçmek için arama yapılabilen açılır liste (ör. ekimin serası).</summary>
internal sealed class IliskiAlani(string ozellik, string etiket, string grup, Func<IEnumerable<SecimOgesi>> kaynak)
    : AlanTanimi(ozellik, etiket, grup)
{
    public bool BosOlabilir { get; init; }

    protected override BaseEdit EditorOlustur()
    {
        var editor = new LookUpEdit();
        editor.Properties.ValueMember = nameof(SecimOgesi.Id);
        editor.Properties.DisplayMember = nameof(SecimOgesi.Metin);
        editor.Properties.Columns.Add(new LookUpColumnInfo(nameof(SecimOgesi.Metin)));
        editor.Properties.ShowHeader = false;
        editor.Properties.ShowFooter = false;
        editor.Properties.SearchMode = SearchMode.AutoFilter;
        editor.Properties.TextEditStyle = TextEditStyles.Standard;
        editor.Properties.NullText = string.Empty;
        editor.Properties.DropDownRows = 10;
        editor.Properties.AllowNullInput = BosOlabilir ? DefaultBoolean.True : DefaultBoolean.False;
        if (Ornek is null)
        {
            editor.Properties.NullValuePrompt = BosOlabilir ? "(Seçilmedi)" : "Listeden seçin...";
            editor.Properties.NullValuePromptShowForEmptyValue = true;
        }

        if (BosOlabilir)
        {
            var temizle = new EditorButton(ButtonPredefines.Clear) { ToolTip = "Seçimi temizle" };
            editor.Properties.Buttons.Add(temizle);
            editor.ButtonClick += (_, e) =>
            {
                if (e.Button == temizle)
                    editor.EditValue = null;
            };
        }

        return editor;
    }

    public override void SecenekleriYukle(BaseEdit editor)
    {
        var liste = (LookUpEdit)editor;
        object? secili = liste.EditValue;
        liste.Properties.DataSource = kaynak().ToList();
        liste.EditValue = secili;
    }

    public override void DegerYaz(BaseEdit editor, object? deger) =>
        editor.EditValue = deger is int id && id > 0 ? id : null;
}

internal sealed class OnayAlani(string ozellik, string etiket, string grup, string acikMetni, string kapaliMetni)
    : AlanTanimi(ozellik, etiket, grup)
{
    protected override BaseEdit EditorOlustur()
    {
        var editor = new ToggleSwitch();
        editor.Properties.OnText = acikMetni;
        editor.Properties.OffText = kapaliMetni;
        return editor;
    }

    public override object? DegerOku(BaseEdit editor) => editor.EditValue is true;
}

/// <summary>Renk seçici; kayıtta "#RRGGBB" metni olarak saklanır.</summary>
internal sealed class RenkAlani(string ozellik, string etiket, string grup) : AlanTanimi(ozellik, etiket, grup)
{
    protected override BaseEdit EditorOlustur()
    {
        var editor = new ColorPickEdit();
        editor.Properties.ShowSystemColors = false;
        editor.Properties.ShowWebColors = false;
        editor.Properties.ColorAlignment = HorzAlignment.Near;
        return editor;
    }

    public override object? DegerOku(BaseEdit editor) =>
        editor.EditValue is Color renk && !renk.IsEmpty ? $"#{renk.R:X2}{renk.G:X2}{renk.B:X2}" : null;

    public override void DegerYaz(BaseEdit editor, object? deger) =>
        editor.EditValue = YesilTema.RenkOku(deger as string, YesilTema.Ana);
}
