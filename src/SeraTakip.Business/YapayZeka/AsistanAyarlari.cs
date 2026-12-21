using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Runtime.Versioning;

namespace SeraTakip.Business.YapayZeka;

/// <summary>API anahtarının nereden geldiği.</summary>
public enum AnahtarKaynagi
{
    Yok,
    OrtamDegiskeni,
    KayitliAnahtar
}

/// <summary>
/// Sera Asistanı ayarları: Gemini API anahtarı ve model.
/// <para>
/// Anahtar repoya ya da proje klasörüne yazılmaz. Önce <c>GEMINI_API_KEY</c> ortam değişkenine bakılır;
/// yoksa kullanıcının girdiği anahtar Windows DPAPI ile yalnızca bu Windows hesabının çözebileceği
/// biçimde şifrelenip <c>%LOCALAPPDATA%\SeraTakip\asistan.json</c> dosyasında saklanır.
/// </para>
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class AsistanAyarlari
{
    public const string OrtamDegiskeni = "GEMINI_API_KEY";

    // Şifrelemeyi bu uygulamaya özgü kılar; gizli değildir (asıl koruma Windows hesabıdır).
    private static readonly byte[] Tuz = Encoding.UTF8.GetBytes("SeraTakip.SeraAsistani.v1");

    private static string DosyaYolu => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeraTakip", "asistan.json");

    public string Model { get; set; } = GeminiIstemcisi.VarsayilanModel;

    /// <summary>Kullanıcının uygulamada girdiği anahtar (bellekte açık, diskte şifreli).</summary>
    public string? KayitliAnahtar { get; set; }

    public AnahtarKaynagi Kaynak =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(OrtamDegiskeni)) ? AnahtarKaynagi.OrtamDegiskeni
        : !string.IsNullOrWhiteSpace(KayitliAnahtar) ? AnahtarKaynagi.KayitliAnahtar
        : AnahtarKaynagi.Yok;

    /// <summary>Kullanılacak anahtar: ortam değişkeni varsa o, yoksa kayıtlı anahtar.</summary>
    public string? EtkinAnahtar => Kaynak switch
    {
        AnahtarKaynagi.OrtamDegiskeni => Environment.GetEnvironmentVariable(OrtamDegiskeni)!.Trim(),
        AnahtarKaynagi.KayitliAnahtar => KayitliAnahtar!.Trim(),
        _ => null
    };

    public bool HazirMi => Kaynak != AnahtarKaynagi.Yok;

    /// <summary>Ayarlara göre bir yapay zeka istemcisi oluşturur.</summary>
    public IYapayZekaIstemcisi IstemciOlustur() => new GeminiIstemcisi(EtkinAnahtar ?? string.Empty, Model);

    public static AsistanAyarlari Yukle()
    {
        var ayarlar = new AsistanAyarlari();
        if (!File.Exists(DosyaYolu))
            return ayarlar;

        try
        {
            var kayit = JsonSerializer.Deserialize<Kayit>(File.ReadAllText(DosyaYolu));
            if (!string.IsNullOrWhiteSpace(kayit?.Model))
                ayarlar.Model = kayit.Model;
            if (!string.IsNullOrEmpty(kayit?.SifreliAnahtar))
                ayarlar.KayitliAnahtar = Coz(kayit.SifreliAnahtar);
        }
        catch (Exception ex) when (ex is JsonException or CryptographicException or FormatException or IOException)
        {
            // Bozuk ya da başka bir Windows hesabında şifrelenmiş dosya: anahtar yeniden girilir.
        }

        return ayarlar;
    }

    public void Kaydet()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
        var kayit = new Kayit(Model, string.IsNullOrWhiteSpace(KayitliAnahtar) ? null : Sifrele(KayitliAnahtar.Trim()));
        File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(kayit, new JsonSerializerOptions { WriteIndented = true }));
    }

    /// <summary>Anahtarın yalnızca başını ve sonunu gösterir (ör. "AIza…x9Qk").</summary>
    public static string Maskele(string? anahtar) =>
        string.IsNullOrWhiteSpace(anahtar) ? "—"
        : anahtar.Length <= 10 ? new string('•', anahtar.Length)
        : $"{anahtar[..4]}…{anahtar[^4..]}";

    private static string Sifrele(string metin) =>
        Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(metin), Tuz, DataProtectionScope.CurrentUser));

    private static string Coz(string sifreli) =>
        Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(sifreli), Tuz, DataProtectionScope.CurrentUser));

    private sealed record Kayit(string? Model, string? SifreliAnahtar);
}
