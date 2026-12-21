using System.Text.RegularExpressions;

namespace SeraTakip.UI.Kontroller;

/// <summary>
/// Yapay zekanın ürettiği Markdown metnini DevExpress etiketlerinin anladığı basit HTML biçimine çevirir.
/// Kalın/italik yazı, başlıklar, madde işaretleri, numaralı listeler, satır içi kod ve tablolar desteklenir.
/// </summary>
internal static partial class MarkdownHtml
{
    private const string Girinti = "      ";

    public static string Donustur(string? markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            return string.Empty;

        var satirlar = markdown.Replace("\r\n", "\n").Trim('\n').Split('\n');
        var sonuc = new List<string>(satirlar.Length);
        bool oncekiBos = false;

        foreach (string hamSatir in satirlar)
        {
            string satir = hamSatir.TrimEnd();

            if (satir.Length == 0 || YatayCizgi().IsMatch(satir))
            {
                // Arka arkaya boş satırlar tek boşluğa indirilir.
                if (!oncekiBos && sonuc.Count > 0)
                    sonuc.Add(string.Empty);
                oncekiBos = true;
                continue;
            }

            oncekiBos = false;

            if (satir.StartsWith("```"))
                continue; // Kod bloğu sınırları gösterilmez; içerik düz metin olarak kalır.

            Match m;
            if ((m = Baslik().Match(satir)).Success)
            {
                sonuc.Add($"<b>{SatirIci(m.Groups[2].Value)}</b>");
            }
            else if ((m = Madde().Match(satir)).Success)
            {
                bool icMadde = m.Groups[1].Value.Replace("\t", "    ").Length >= 2;
                sonuc.Add((icMadde ? Girinti + Girinti + "◦ " : Girinti + "• ") + SatirIci(m.Groups[2].Value));
            }
            else if ((m = Numarali().Match(satir)).Success)
            {
                sonuc.Add($"{Girinti}{m.Groups[2].Value}. {SatirIci(m.Groups[3].Value)}");
            }
            else if (satir.TrimStart().StartsWith('|'))
            {
                string? tabloSatiri = TabloSatiri(satir, sonuc.Count == 0 || !sonuc[^1].Contains(" │ "));
                if (tabloSatiri is not null)
                    sonuc.Add(tabloSatiri);
            }
            else if (satir.TrimStart().StartsWith('>'))
            {
                sonuc.Add($"<i>{SatirIci(satir.TrimStart().TrimStart('>').Trim())}</i>");
            }
            else
            {
                sonuc.Add(SatirIci(satir.Trim()));
            }
        }

        while (sonuc.Count > 0 && sonuc[^1].Length == 0)
            sonuc.RemoveAt(sonuc.Count - 1);

        return string.Join("<br>", sonuc);
    }

    /// <summary>Düz metni HTML etiketi olarak yorumlanmayacak biçime getirir.</summary>
    public static string Kacir(string metin) =>
        metin.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    /// <summary>Düz metni (ör. kullanıcının yazdığı soru) satır sonlarını koruyarak HTML'e çevirir.</summary>
    public static string DuzMetin(string metin) =>
        Kacir(metin.Replace("\r\n", "\n").Trim()).Replace("\n", "<br>");

    private static string SatirIci(string metin)
    {
        string s = Kacir(metin);
        s = SatirIciKod().Replace(s, "<color=#1B5E20>$1</color>");
        s = Kalin().Replace(s, "<b>$2</b>");
        s = Italik().Replace(s, "<i>$1</i>");
        s = Baglanti().Replace(s, m => $"<href={m.Groups[2].Value}>{m.Groups[1].Value}</href>");
        return s;
    }

    private static string? TabloSatiri(string satir, bool ilkSatir)
    {
        var hucreler = satir.Trim().Trim('|').Split('|').Select(h => h.Trim()).ToList();
        if (hucreler.All(h => TabloAyirici().IsMatch(h)))
            return null; // |---|---| ayırıcı satırı

        string metin = string.Join(" │ ", hucreler.Select(SatirIci));
        return ilkSatir ? $"<b>{metin}</b>" : metin;
    }

    [GeneratedRegex(@"^\s*(#{1,6})\s+(.*)$")]
    private static partial Regex Baslik();

    [GeneratedRegex(@"^(\s*)[-*+•]\s+(.*)$")]
    private static partial Regex Madde();

    [GeneratedRegex(@"^(\s*)(\d+)[.)]\s+(.*)$")]
    private static partial Regex Numarali();

    [GeneratedRegex(@"^\s*([-*_]\s*){3,}$")]
    private static partial Regex YatayCizgi();

    [GeneratedRegex(@"^:?-{2,}:?$")]
    private static partial Regex TabloAyirici();

    [GeneratedRegex(@"`([^`]+)`")]
    private static partial Regex SatirIciKod();

    [GeneratedRegex(@"(\*\*|__)(.+?)\1")]
    private static partial Regex Kalin();

    [GeneratedRegex(@"(?<![\w*])\*(?!\s)([^*\n]+?)(?<!\s)\*(?![\w*])")]
    private static partial Regex Italik();

    [GeneratedRegex(@"\[([^\]]+)\]\((https?://[^\s)]+)\)")]
    private static partial Regex Baglanti();
}
