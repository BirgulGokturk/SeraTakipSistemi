using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using SeraTakip.Business.Exceptions;

namespace SeraTakip.Business.YapayZeka;

/// <summary>
/// Google Gemini API'sini (generateContent) HttpClient ile çağıran istemci.
/// API anahtarı yalnızca istek başlığında (x-goog-api-key) gönderilir; adrese ya da kayıtlara yazılmaz.
/// </summary>
public sealed class GeminiIstemcisi : IYapayZekaIstemcisi
{
    /// <summary>Ücretsiz katmanda kullanılabilen, hızlı ve ekonomik kararlı model.</summary>
    public const string VarsayilanModel = "gemini-3.5-flash-lite";

    /// <summary>Model listesi alınamazsa ayarlar ekranında önerilen modeller.</summary>
    public static readonly IReadOnlyList<string> OnerilenModeller =
        [VarsayilanModel, "gemini-3.6-flash", "gemini-helium"];

    private const string TemelAdres = "https://generativelanguage.googleapis.com/v1beta/";
    private const int AzamiCiktiToken = 4096;

    // Uygulama boyunca tek HttpClient kullanılır (her istekte yenisini açmak soket tüketir).
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(90) };

    private readonly string _anahtar;

    public GeminiIstemcisi(string apiAnahtari, string? model = null)
    {
        if (string.IsNullOrWhiteSpace(apiAnahtari))
            throw new YapayZekaException(YapayZekaHataTuru.AnahtarYok, "Gemini API anahtarı girilmemiş.");

        _anahtar = apiAnahtari.Trim();
        Model = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();
    }

    public string SaglayiciAdi => "Google Gemini";

    public string Model { get; }

    public async Task<YapayZekaYaniti> YanitUretAsync(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar,
        CancellationToken iptal = default)
    {
        if (mesajlar.Count == 0)
            throw new ArgumentException("En az bir mesaj gönderilmelidir.", nameof(mesajlar));

        var govde = new JsonObject
        {
            ["systemInstruction"] = new JsonObject { ["parts"] = new JsonArray(MetinParcasi(sistemTalimati)) },
            ["contents"] = new JsonArray(mesajlar.Select(m => (JsonNode)new JsonObject
            {
                ["role"] = m.Rol == MesajRolu.Kullanici ? "user" : "model",
                ["parts"] = new JsonArray(MetinParcasi(m.Metin))
            }).ToArray()),
            ["generationConfig"] = new JsonObject { ["maxOutputTokens"] = AzamiCiktiToken }
        };

        string adres = $"{TemelAdres}models/{Uri.EscapeDataString(Model)}:generateContent";
        using var istek = new HttpRequestMessage(HttpMethod.Post, adres)
        {
            Content = new StringContent(govde.ToJsonString(), Encoding.UTF8, "application/json")
        };

        string icerik = await GonderAsync(istek, iptal);
        return YanitiCoz(icerik, Model);
    }

    /// <summary>Anahtarın erişebildiği ve metin üretebilen modelleri listeler.</summary>
    public static async Task<IReadOnlyList<string>> ModelleriListeleAsync(string apiAnahtari, CancellationToken iptal = default)
    {
        var istemci = new GeminiIstemcisi(apiAnahtari);
        var modeller = new List<string>();
        string? sayfa = null;
        do
        {
            string adres = $"{TemelAdres}models?pageSize=1000" + (sayfa is null ? "" : $"&pageToken={Uri.EscapeDataString(sayfa)}");
            using var istek = new HttpRequestMessage(HttpMethod.Get, adres);
            var kok = JsonNode.Parse(await istemci.GonderAsync(istek, iptal));

            foreach (var model in kok?["models"]?.AsArray() ?? [])
            {
                bool metinUretir = model?["supportedGenerationMethods"]?.AsArray()
                    .Any(y => y?.GetValue<string>() == "generateContent") == true;
                string? ad = model?["name"]?.GetValue<string>();
                if (metinUretir && ad is not null)
                    modeller.Add(ad.StartsWith("models/") ? ad["models/".Length..] : ad);
            }

            sayfa = kok?["nextPageToken"]?.GetValue<string>();
        } while (!string.IsNullOrEmpty(sayfa));

        return modeller.Distinct().Order(StringComparer.Ordinal).ToList();
    }

    // ------------------------------------------------------------------ Yardımcılar

    private static JsonObject MetinParcasi(string metin) => new() { ["text"] = metin };

    private async Task<string> GonderAsync(HttpRequestMessage istek, CancellationToken iptal)
    {
        istek.Headers.Add("x-goog-api-key", _anahtar);

        HttpResponseMessage yanit;
        try
        {
            yanit = await Http.SendAsync(istek, iptal);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException(YapayZekaHataTuru.ZamanAsimi,
                "Gemini zamanında yanıt vermedi. Biraz sonra tekrar deneyin.", icHata: ex);
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException(YapayZekaHataTuru.Baglanti,
                "Gemini'ye bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex.Message, ex);
        }

        using (yanit)
        {
            string icerik = await yanit.Content.ReadAsStringAsync(iptal);
            if (!yanit.IsSuccessStatusCode)
                throw HatayaCevir(yanit.StatusCode, icerik);
            return icerik;
        }
    }

    /// <summary>generateContent yanıtından metni çıkarır; engellenmiş ya da boş yanıtları hataya çevirir.</summary>
    internal static YapayZekaYaniti YanitiCoz(string json, string model)
    {
        JsonNode? kok;
        try
        {
            kok = JsonNode.Parse(json);
        }
        catch (JsonException ex)
        {
            throw new YapayZekaException(YapayZekaHataTuru.Diger, "Gemini'den anlaşılamayan bir yanıt geldi.", json, ex);
        }

        string? engel = kok?["promptFeedback"]?["blockReason"]?.GetValue<string>();
        if (engel is not null)
        {
            throw new YapayZekaException(YapayZekaHataTuru.IcerikEngellendi,
                "Soru, Gemini'nin içerik politikası nedeniyle yanıtlanmadı. Soruyu farklı ifade etmeyi deneyin.", engel);
        }

        var aday = kok?["candidates"]?.AsArray().FirstOrDefault();
        string bitis = aday?["finishReason"]?.GetValue<string>() ?? string.Empty;

        // Düşünce özetleri (thought: true) yanıta katılmaz; yalnızca asıl metin alınır.
        var metin = new StringBuilder();
        foreach (var parca in aday?["content"]?["parts"]?.AsArray() ?? [])
        {
            if (parca?["thought"]?.GetValue<bool>() == true)
                continue;
            metin.Append(parca?["text"]?.GetValue<string>());
        }

        if (metin.Length == 0)
        {
            throw bitis is "SAFETY" or "PROHIBITED_CONTENT" or "BLOCKLIST" or "SPII" or "RECITATION"
                ? new YapayZekaException(YapayZekaHataTuru.IcerikEngellendi,
                    "Yanıt, Gemini'nin içerik politikası nedeniyle gösterilmedi. Soruyu farklı ifade etmeyi deneyin.", bitis)
                : new YapayZekaException(YapayZekaHataTuru.Diger,
                    "Gemini boş bir yanıt döndürdü. Tekrar deneyin.", bitis);
        }

        var kullanim = kok?["usageMetadata"];
        return new YapayZekaYaniti(
            metin.ToString().Trim(),
            kok?["modelVersion"]?.GetValue<string>() ?? model,
            kullanim?["promptTokenCount"]?.GetValue<int>(),
            kullanim?["candidatesTokenCount"]?.GetValue<int>(),
            bitis == "MAX_TOKENS");
    }

    /// <summary>HTTP hata yanıtını kullanıcıya anlaşılır bir Türkçe mesaja çevirir.</summary>
    internal static YapayZekaException HatayaCevir(HttpStatusCode kod, string icerik)
    {
        string? servisMesaji = null;
        try
        {
            servisMesaji = JsonNode.Parse(icerik)?["error"]?["message"]?.GetValue<string>();
        }
        catch (JsonException)
        {
            // Gövde JSON değilse özgün metin ayrıntı olarak kalır.
        }

        string ayrinti = $"HTTP {(int)kod}: {servisMesaji ?? icerik}";
        bool anahtarHatasi = servisMesaji?.Contains("API key", StringComparison.OrdinalIgnoreCase) == true
                             || icerik.Contains("API_KEY_INVALID", StringComparison.Ordinal);

        return kod switch
        {
            HttpStatusCode.BadRequest when anahtarHatasi => new YapayZekaException(YapayZekaHataTuru.AnahtarGecersiz,
                "Gemini API anahtarı geçersiz. Ayarlar'dan anahtarı kontrol edin.", ayrinti),
            HttpStatusCode.Unauthorized => new YapayZekaException(YapayZekaHataTuru.AnahtarGecersiz,
                "Gemini API anahtarı geçersiz. Ayarlar'dan anahtarı kontrol edin.", ayrinti),
            HttpStatusCode.Forbidden => new YapayZekaException(YapayZekaHataTuru.IzinYok,
                "Bu API anahtarının Gemini'yi kullanma izni yok (anahtar kısıtlanmış ya da hizmet bu bölgede kapalı olabilir).", ayrinti),
            HttpStatusCode.NotFound => new YapayZekaException(YapayZekaHataTuru.ModelBulunamadi,
                "Seçilen Gemini modeli bulunamadı ya da artık sunulmuyor. Ayarlar'dan başka bir model seçin.", ayrinti),
            HttpStatusCode.TooManyRequests => new YapayZekaException(YapayZekaHataTuru.KotaAsildi,
                "Gemini kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin ya da Ayarlar'dan başka bir model seçin.", ayrinti),
            >= HttpStatusCode.InternalServerError => new YapayZekaException(YapayZekaHataTuru.SunucuHatasi,
                "Gemini şu an yanıt veremiyor. Biraz sonra tekrar deneyin.", ayrinti),
            _ => new YapayZekaException(YapayZekaHataTuru.Diger,
                "Gemini isteği başarısız oldu.", ayrinti)
        };
    }
}
