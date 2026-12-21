namespace SeraTakip.Business.Exceptions;

/// <summary>Yapay zeka isteğinin neden başarısız olduğu.</summary>
public enum YapayZekaHataTuru
{
    AnahtarYok,
    AnahtarGecersiz,
    IzinYok,
    KotaAsildi,
    ModelBulunamadi,
    IcerikEngellendi,
    Baglanti,
    ZamanAsimi,
    SunucuHatasi,
    Diger
}

/// <summary>
/// Yapay zeka servisine yapılan istek başarısız olduğunda fırlatılır.
/// <see cref="Exception.Message"/> kullanıcıya gösterilecek Türkçe açıklamadır;
/// servisin özgün hata metni <see cref="Ayrinti"/> içindedir.
/// </summary>
public class YapayZekaException : Exception
{
    public YapayZekaException(YapayZekaHataTuru tur, string mesaj, string? ayrinti = null, Exception? icHata = null)
        : base(mesaj, icHata)
    {
        Tur = tur;
        Ayrinti = ayrinti;
    }

    public YapayZekaHataTuru Tur { get; }

    public string? Ayrinti { get; }
}
