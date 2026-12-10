using SeraTakip.DataAccess;
using SeraTakip.DataAccess.Context;

namespace SeraTakip.Business.Services;

/// <summary>
/// Arayüz katmanının veri erişim katmanını doğrudan bilmemesi için aracı sınıf.
/// </summary>
public static class VeritabaniServisi
{
    public static string DosyaYolu => VeritabaniAyarlari.DosyaYolu;

    /// <summary>
    /// Veritabanını oluşturur/günceller; boşsa örnek verileri ekler.
    /// </summary>
    public static void Hazirla() => VeritabaniHazirlayici.Hazirla();
}
