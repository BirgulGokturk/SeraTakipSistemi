namespace SeraTakip.Entities.Abstract;

/// <summary>
/// Kendi verisinin geçerli olup olmadığını kontrol edebilen nesneler için sözleşme.
/// </summary>
public interface IDogrulanabilir
{
    /// <summary>
    /// Hatalı alanları açıklayan mesajları döndürür. Liste boşsa nesne geçerlidir.
    /// </summary>
    IReadOnlyList<string> Dogrula();
}
