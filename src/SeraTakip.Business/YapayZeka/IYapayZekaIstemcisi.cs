namespace SeraTakip.Business.YapayZeka;

/// <summary>Sohbetteki bir mesajı kimin yazdığı.</summary>
public enum MesajRolu
{
    Kullanici,
    Asistan
}

/// <summary>Sohbet geçmişindeki tek bir mesaj.</summary>
public sealed record SohbetMesaji(MesajRolu Rol, string Metin);

/// <summary>Yapay zeka servisinden dönen yanıt.</summary>
/// <param name="Metin">Modelin ürettiği metin (Markdown biçiminde olabilir).</param>
/// <param name="Model">Yanıtı üreten model.</param>
/// <param name="GirdiToken">İstekte harcanan girdi token sayısı (servis bildirirse).</param>
/// <param name="CiktiToken">Yanıtta üretilen token sayısı (servis bildirirse).</param>
/// <param name="Kesildi">Yanıt uzunluk sınırına takılıp yarıda kaldıysa true.</param>
public sealed record YapayZekaYaniti(string Metin, string Model, int? GirdiToken, int? CiktiToken, bool Kesildi);

/// <summary>
/// Bir yapay zeka (büyük dil modeli) servisine metin gönderip yanıt alan istemci.
/// Uygulama yalnızca bu arayüzü bilir; Gemini dışında bir servise geçmek için
/// yeni bir sınıfın bu arayüzü uygulaması yeterlidir.
/// </summary>
public interface IYapayZekaIstemcisi
{
    /// <summary>Servisin kullanıcıya gösterilen adı (ör. "Google Gemini").</summary>
    string SaglayiciAdi { get; }

    /// <summary>Kullanılan model.</summary>
    string Model { get; }

    /// <summary>Sistem talimatı ve sohbet geçmişiyle modelden bir yanıt ister.</summary>
    /// <exception cref="Exceptions.YapayZekaException">Servis hata döndürdüğünde ya da ulaşılamadığında.</exception>
    Task<YapayZekaYaniti> YanitUretAsync(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar,
        CancellationToken iptal = default);
}
