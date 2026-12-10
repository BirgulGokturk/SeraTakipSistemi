namespace SeraTakip.Business.Exceptions;

/// <summary>
/// Kaydedilmek istenen nesne doğrulama kurallarına uymadığında fırlatılır.
/// </summary>
public class GecersizVeriException : Exception
{
    public IReadOnlyList<string> Hatalar { get; }

    public GecersizVeriException(IReadOnlyList<string> hatalar)
        : base("Girilen bilgilerde hata var:" + Environment.NewLine +
               string.Join(Environment.NewLine, hatalar.Select(h => "• " + h)))
    {
        Hatalar = hatalar;
    }
}
