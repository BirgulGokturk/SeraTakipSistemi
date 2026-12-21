using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text;
using SeraTakip.Business.Models;
using SeraTakip.Business.Services;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;

namespace SeraTakip.Business.YapayZeka;

/// <summary>
/// "Sera Asistanı": veritabanındaki güncel sera bilgilerini kısa bir metne dönüştürüp
/// yapay zeka modeline bağlam olarak verir; kullanıcının sorularını ve günlük özeti bu bağlamla yanıtlatır.
/// Personelin telefon numarası gibi iletişim bilgileri bağlama eklenmez.
/// </summary>
public sealed class SeraAsistaniServisi
{
    /// <summary>Modele gönderilen en fazla geçmiş mesaj sayısı (eski mesajlar düşülür).</summary>
    public const int GecmisSiniri = 12;

    public const string GunlukOzetIstegi =
        "Bugün için kısa bir sera brifingi hazırla. Şu başlıkları kalın yaz ve bu sırayla kullan: " +
        "**Öncelikli işler** (geciken ve bugünkü bakımlar, en çok gecikenden başlayarak), **Ortam uyarıları**, " +
        "**Stok**, **Yaklaşan hasatlar**, **Öneriler** (en fazla 3 somut öneri). " +
        "Her başlığın altına en fazla 4 kısa madde yaz; sorun yoksa \"Sorun yok\" yaz. Toplam 200 kelimeyi geçme.";

    private const int ListeSiniri = 40;

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly IYapayZekaIstemcisi _istemci;

    public SeraAsistaniServisi(IYapayZekaIstemcisi istemci)
    {
        _istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
    }

    public string SaglayiciAdi => _istemci.SaglayiciAdi;

    public string Model => _istemci.Model;

    /// <summary>Kullanıcının sorusunu güncel sera verileri ve sohbet geçmişiyle birlikte modele sorar.</summary>
    public Task<YapayZekaYaniti> SoruSorAsync(string soru, IReadOnlyList<SohbetMesaji> gecmis, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
            throw new ArgumentException("Soru boş olamaz.", nameof(soru));

        var mesajlar = gecmis.TakeLast(GecmisSiniri).ToList();
        // Geçmiş, modelin beklediği gibi kullanıcı mesajıyla başlamalı.
        while (mesajlar.Count > 0 && mesajlar[0].Rol != MesajRolu.Kullanici)
            mesajlar.RemoveAt(0);
        mesajlar.Add(new SohbetMesaji(MesajRolu.Kullanici, soru.Trim()));

        return _istemci.YanitUretAsync(SistemTalimati(VeriOzetiOlustur()), mesajlar, iptal);
    }

    /// <summary>Bugünün işleri, uyarıları ve önerilerinden oluşan kısa bir brifing ister.</summary>
    public Task<YapayZekaYaniti> GunlukOzetAsync(CancellationToken iptal = default) =>
        _istemci.YanitUretAsync(SistemTalimati(VeriOzetiOlustur()),
            [new SohbetMesaji(MesajRolu.Kullanici, GunlukOzetIstegi)], iptal);

    /// <summary>Modelin rolünü, kurallarını ve sera verilerini içeren sistem talimatı.</summary>
    public static string SistemTalimati(string veriOzeti) => $"""
        Sen "Sera Asistanı"sın: sera ekimlerini, bakımlarını, ortam ölçümlerini, hasatlarını ve malzeme stoklarını takip eden "Sera Takip Sistemi" uygulamasının içinde çalışan yardımcı asistansın. Kullanıcılar sera sorumluları ve ziraat çalışanlarıdır.

        Kurallar:
        - Her zaman Türkçe, kısa ve net yanıt ver. Uygun olduğunda madde işaretleri kullan; en önemli bilgiyi başa yaz.
        - Uygulamadaki kayıtlarla ilgili sorularda yalnızca aşağıdaki "Sera verileri" bölümüne dayan. Orada olmayan bir kaydı, sayıyı ya da tarihi uydurma; veri yoksa bunu açıkça söyle.
        - Genel tarım bilgisi verebilirsin (ör. bir bitki için uygun sıcaklık, hastalık belirtileri), ama bunu "genel bilgi olarak" diyerek uygulama verilerinden ayır.
        - Uygulamada kayıt ekleyemez, değiştiremez ya da silemezsin. Bir işlem gerekiyorsa hangi ekrandan yapılacağını söyle. Ekranlar: Gösterge paneli, Raporlar, Sera Asistanı, Seralar, Ekimler, Hasatlar, Bakım planı, Bakım takvimi, Ortam ölçümleri, Bitki türleri, Bakım türleri, Personel, Malzemeler.
        - İlaç ya da gübre dozu önerirken ürün etiketine ve bir ziraat mühendisine danışılması gerektiğini hatırlat.
        - Tarihleri gg.aa.yyyy biçiminde yaz. Tablo kullanma; listeler yeterli.
        - Sera ve tarımla ilgisi olmayan isteklerde, bu uygulamada yalnızca sera konularında yardımcı olabileceğini kibarca söyle.

        # Sera verileri
        {veriOzeti}
        """;

    /// <summary>
    /// Veritabanındaki güncel durumu modele verilecek kısa bir Markdown metnine dönüştürür.
    /// Kullanıcı bu metni "Gönderilen veriler" penceresinde görebilir.
    /// </summary>
    public static string VeriOzetiOlustur()
    {
        var bugun = DateTime.Today;
        var ozet = new GostergePaneliServisi().OzetGetir();
        var raporServisi = new RaporServisi();
        var analiz = raporServisi.AnalizGetir(new RaporDonemi(bugun.AddDays(-29), bugun));
        var ekimler = new EkimServisi().Listele()
            .Where(e => e.Durum is EkimDurumu.Ekildi or EkimDurumu.Buyuyor or EkimDurumu.HasatDonemi)
            .OrderBy(e => e.Sera.Ad).ThenBy(e => e.EkimTarihi)
            .ToList();
        var seralar = new KayitServisi<Sera>().Listele().OrderBy(s => s.Ad).ToList();
        var bitkiler = new KayitServisi<BitkiTuru>().Listele().OrderBy(b => b.Ad).ToList();
        var planlananlar = raporServisi.BakimRaporu(new RaporDonemi(bugun.AddDays(1), bugun.AddDays(7)))
            .Where(b => b.Durum == "Planlandı")
            .OrderBy(b => b.PlanlananTarih)
            .ToList();
        var stoklar = raporServisi.StokRaporu();

        var m = new StringBuilder();
        m.AppendLine($"Bugün: {bugun.ToString("dd.MM.yyyy dddd", Turkce)}");

        m.AppendLine().AppendLine("## Genel durum");
        m.AppendLine($"- Aktif sera: {ozet.AktifSeraSayisi}; aktif ekim: {ozet.AktifEkimSayisi} (toplam {Sayi(ozet.ToplamFideSayisi)} fide)");
        m.AppendLine($"- Bugün planlı bakım: {ozet.BugunkuBakimSayisi} (bugün yapılan: {ozet.BugunTamamlananBakimSayisi}); geciken bakım: {ozet.GecikenBakimSayisi}");
        m.AppendLine($"- Kritik seviyedeki malzeme: {ozet.KritikStokSayisi}; bu ay hasat: {Sayi(ozet.BuAyHasatKg)} kg");
        m.AppendLine($"- Ortam koşulu uygun olmayan sera: {ozet.UyariVerenSeraSayisi}");

        m.AppendLine().AppendLine("## Seralar ve son ortam ölçümleri");
        var durumlar = ozet.SeraDurumlari.ToDictionary(d => d.SeraId);
        foreach (var sera in seralar)
        {
            string tanim = $"{sera.Ad} ({Ad(sera.Tip)}, {Sayi(sera.AlanM2)} m²{(string.IsNullOrWhiteSpace(sera.Konum) ? "" : ", " + sera.Konum)})";
            if (!sera.Aktif)
            {
                m.AppendLine($"- {tanim}: kullanım dışı");
                continue;
            }

            if (durumlar.TryGetValue(sera.Id, out var d) && d.SonOlcumZamani is not null)
            {
                m.AppendLine($"- {tanim}: bitkiler {Bos(d.Bitkiler, "yok")}; son ölçüm {d.SonOlcumZamani:dd.MM.yyyy HH:mm}, " +
                             $"{Sayi(d.Sicaklik ?? 0)} °C, nem %{d.Nem}; değerlendirme: {Bos(d.Degerlendirme, "uygun")}");
            }
            else
            {
                m.AppendLine($"- {tanim}: bitkiler {Bos(durumlar.GetValueOrDefault(sera.Id)?.Bitkiler, "yok")}; ölçüm kaydı yok");
            }
        }

        m.AppendLine().AppendLine("## Aktif ekimler");
        if (ekimler.Count == 0)
            m.AppendLine("- Aktif ekim yok");
        foreach (var e in ekimler)
        {
            string hasat = e.TahminiHasatTarihi is DateTime t ? $"; tahmini hasat {t:dd.MM.yyyy}" : "";
            m.AppendLine($"- {e.BitkiTuru.Ad} · {e.Sera.Ad} · ekim {e.EkimTarihi:dd.MM.yyyy} ({e.GecenGun} gün önce) · " +
                         $"{Sayi(e.FideSayisi)} fide · {Ad(e.Durum)}{hasat}");
        }

        m.AppendLine().AppendLine("## Geciken ve bugünkü bakımlar");
        if (ozet.BekleyenIsler.Count == 0)
            m.AppendLine("- Yok");
        foreach (var i in ozet.BekleyenIsler.OrderByDescending(i => i.GecikmeGun).Take(ListeSiniri))
        {
            m.AppendLine($"- {i.PlanlananTarih:dd.MM.yyyy} · {i.BakimTuru} · {i.Bitki} · {i.Sera} · sorumlu: {Bos(i.Personel, "atanmamış")} · {i.DurumMetni}");
        }

        m.AppendLine().AppendLine("## Önümüzdeki 7 günün planlı bakımları");
        if (planlananlar.Count == 0)
            m.AppendLine("- Yok");
        foreach (var b in planlananlar.Take(ListeSiniri))
            m.AppendLine($"- {b.PlanlananTarih:dd.MM.yyyy} · {b.BakimTuru} · {b.Bitki} · {b.Sera} · sorumlu: {Bos(b.Sorumlu, "atanmamış")}");

        m.AppendLine().AppendLine($"## Yaklaşan hasatlar ({GostergePaneliServisi.YaklasanHasatGunu} gün içinde)");
        if (ozet.YaklasanHasatlar.Count == 0)
            m.AppendLine("- Yok");
        foreach (var h in ozet.YaklasanHasatlar)
            m.AppendLine($"- {h.Bitki} · {h.Sera} · tahmini {h.TahminiHasatTarihi:dd.MM.yyyy} ({h.KalanMetni})");

        m.AppendLine().AppendLine("## Malzeme stokları");
        foreach (var s in stoklar)
            m.AppendLine($"- {s.Malzeme} ({s.Tur}): {Sayi(s.Stok)} {s.Birim}, kritik seviye {Sayi(s.KritikSeviye)} → {s.Durum}");

        m.AppendLine().AppendLine("## Son 30 gün");
        m.AppendLine($"- Hasat: {Sayi(analiz.ToplamHasatKg)} kg, {analiz.HasatSayisi} hasat" +
                     (analiz.HasatSayisi > 0 ? $" (en çok: {analiz.EnCokHasatEdilen})" : ""));
        m.AppendLine($"- Vadesi gelen bakım: {analiz.VadesiGelenBakim}; yapılan: {analiz.YapilanBakim}; " +
                     $"zamanında yapılan: {analiz.ZamanindaYapilanBakim}; geciken: {analiz.GecikenBakim}");

        m.AppendLine().AppendLine("## Bitki türlerinin ideal koşulları");
        foreach (var b in bitkiler)
        {
            m.AppendLine($"- {b.Ad} ({Ad(b.Kategori)}): {Sayi(b.MinSicaklik)}–{Sayi(b.MaxSicaklik)} °C, nem %{b.MinNem}–{b.MaxNem}, " +
                         $"{b.SulamaAraligiGun} günde bir sulama, hasat süresi {b.HasatSuresiGun} gün");
        }

        return m.ToString().TrimEnd();
    }

    private static string Sayi(decimal deger) => deger.ToString("#,##0.##", Turkce);

    private static string Sayi(int deger) => deger.ToString("#,##0", Turkce);

    private static string Bos(string? metin, string yerine) => string.IsNullOrWhiteSpace(metin) ? yerine : metin;

    private static string Ad(Enum deger) =>
        deger.GetType().GetField(deger.ToString())?.GetCustomAttribute<DisplayAttribute>()?.Name ?? deger.ToString();
}
