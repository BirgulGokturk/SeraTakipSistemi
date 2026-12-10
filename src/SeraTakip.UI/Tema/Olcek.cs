namespace SeraTakip.UI.Tema;

/// <summary>
/// Kodla oluşturulan kontrollerin piksel ölçülerini ekran ölçeğine (DPI) göre büyütür.
/// Ölçüler 100% ölçek (96 DPI) için yazılır.
/// </summary>
internal static class Olcek
{
    private static readonly float Oran = HesaplaOran();

    public static int Px(int deger) => (int)Math.Round(deger * Oran);

    public static Padding Bosluk(int sol, int ust, int sag, int alt) => new(Px(sol), Px(ust), Px(sag), Px(alt));

    public static Padding Bosluk(int hepsi) => new(Px(hepsi));

    private static float HesaplaOran()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        return g.DpiX / 96f;
    }
}
