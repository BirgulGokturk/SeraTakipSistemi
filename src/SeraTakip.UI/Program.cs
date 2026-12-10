using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using SeraTakip.Business.Services;
using SeraTakip.UI.Forms;

namespace SeraTakip.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        // Yakalanmamış hatalar uygulamayı kapatmasın; kullanıcıya anlaşılır bir mesaj gösterilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            XtraMessageBox.Show(e.Exception.Message, "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        try
        {
            VeritabaniServisi.Hazirla();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show($"Veritabanı hazırlanamadı:{Environment.NewLine}{ex.Message}",
                "Sera Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AnaForm());
    }
}
