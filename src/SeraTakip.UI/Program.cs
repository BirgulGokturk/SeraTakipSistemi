using System.Globalization;
using DevExpress.XtraEditors;
using SeraTakip.Business.Services;
using SeraTakip.UI.Forms;
using SeraTakip.UI.Tema;

namespace SeraTakip.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Tarih, sayı ve para biçimleri her bilgisayarda Türkçe olsun.
        var turkce = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = turkce;
        Thread.CurrentThread.CurrentCulture = turkce;
        Thread.CurrentThread.CurrentUICulture = turkce;

        TurkceMetinler.Uygula();
        YesilTema.Uygula();

        // Yakalanmamış hatalar uygulamayı kapatmasın; kullanıcıya anlaşılır bir mesaj gösterilsin.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            XtraMessageBox.Show(e.Exception.Message, "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        // Önce karşılama ekranı açılır; veritabanı orada arka planda hazırlanır.
        // "Uygulamaya giriş" seçilince ana pencere uygulamanın ana formu olur ve karşılama ekranı kapanır.
        // Karşılama ekranında "Çıkış" seçilirse uygulama sona erer.
        var karsilama = new KarsilamaFormu();
        var baglam = new ApplicationContext(karsilama);
        karsilama.AnaPencereAcildi += (_, anaPencere) => baglam.MainForm = anaPencere;
        Application.Run(baglam);
    }
}
