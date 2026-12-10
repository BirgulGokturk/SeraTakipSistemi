namespace SeraTakip.Business.Exceptions;

/// <summary>
/// Bir iş kuralı ihlal edildiğinde fırlatılır
/// (ör. ekimi olan bir serayı silmeye çalışmak).
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
    }
}
