namespace SeraTakip.DataAccess.Context;

/// <summary>
/// SQLite veritabanı dosyasının konumunu belirler.
/// Dosya, kullanıcının yerel uygulama verileri klasöründe tutulur:
/// %LOCALAPPDATA%\SeraTakip\seratakip.db
/// </summary>
public static class VeritabaniAyarlari
{
    public static string DosyaYolu { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SeraTakip",
        "seratakip.db");

    public static string BaglantiCumlesi => $"Data Source={DosyaYolu}";

    public static void KlasoruOlustur() => Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
}
