using DevExpress.Utils;
using DevExpress.XtraEditors;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Forms;

/// <summary>
/// Sera Asistanı'nın her soruyla birlikte yapay zeka servisine gönderdiği veri özetini gösterir.
/// Kullanıcı hangi bilgilerin paylaşıldığını buradan görebilir.
/// </summary>
internal sealed class VeriOnizlemeFormu : XtraForm
{
    public VeriOnizlemeFormu(string veriOzeti, string saglayici)
    {
        Text = "Asistana gönderilen veriler";
        IconOptions.SvgImage = Ikonlar.Asistan;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        ClientSize = new Size(Px(760), Px(620));
        MinimumSize = new Size(Px(520), Px(400));
        Padding = Bosluk(20, 16, 20, 12);
        Appearance.BackColor = YesilTema.Kart;
        Appearance.Options.UseBackColor = true;

        var aciklama = new LabelControl
        {
            AllowHtmlString = true,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Dock = DockStyle.Top,
            Padding = Bosluk(0, 0, 0, 10),
            Text = $"Her soruyla birlikte aşağıdaki özet <b>{saglayici}</b> servisine gönderilir. " +
                   "Özet, sorunun sorulduğu andaki kayıtlardan oluşturulur; personelin telefon numarası gibi iletişim bilgileri eklenmez."
        };
        aciklama.Appearance.ForeColor = YesilTema.SolukYazi;
        aciklama.Appearance.TextOptions.WordWrap = WordWrap.Wrap;

        var metin = new MemoEdit { Dock = DockStyle.Fill, Text = veriOzeti.ReplaceLineEndings("\r\n") };
        metin.Properties.ReadOnly = true;
        metin.Properties.ScrollBars = ScrollBars.Vertical;
        metin.Properties.Appearance.Font = new Font("Consolas", 9.75f);

        var alt = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = Px(48),
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = YesilTema.Kart,
            Padding = Bosluk(0, 10, 0, 0)
        };
        var kapat = Dugmeler.Olustur("Kapat", Ikonlar.Vazgec);
        kapat.DialogResult = DialogResult.Cancel;
        kapat.Margin = Bosluk(8, 0, 0, 0);
        var kopyala = Dugmeler.Olustur("Kopyala", Ikonlar.Belge, "Özeti panoya kopyalar");
        kopyala.Margin = Bosluk(8, 0, 0, 0);
        kopyala.Click += (_, _) =>
        {
            Clipboard.SetText(veriOzeti);
            Dugmeler.MetniAyarla(kopyala, "Kopyalandı ✓");
        };
        alt.Controls.Add(kapat);
        alt.Controls.Add(kopyala);

        var bilgi = new LabelControl
        {
            Text = $"{veriOzeti.Length:N0} karakter",
            Margin = Bosluk(0, 10, 12, 0)
        };
        bilgi.Appearance.ForeColor = YesilTema.SolukYazi;
        alt.Controls.Add(bilgi);

        Controls.Add(metin);
        Controls.Add(aciklama);
        Controls.Add(alt);
        CancelButton = kapat;
    }
}
