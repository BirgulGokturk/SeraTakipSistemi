using System.Linq.Expressions;
using SeraTakip.Entities.Concrete;

namespace SeraTakip.Business.Services;

// Listelerken ilişkili tabloları da getiren servisler.
// İş kuralları 2. haftada bu sınıflara eklenecek.

public class EkimServisi : KayitServisi<Ekim>
{
    protected override Expression<Func<Ekim, object?>>[] Iliskiler =>
    [
        e => e.Sera,
        e => e.BitkiTuru,
    ];
}

public class BakimKaydiServisi : KayitServisi<BakimKaydi>
{
    protected override Expression<Func<BakimKaydi, object?>>[] Iliskiler =>
    [
        b => b.Ekim.Sera,
        b => b.Ekim.BitkiTuru,
        b => b.BakimTuru,
        b => b.Personel,
        b => b.Malzeme,
    ];
}

public class OrtamOlcumuServisi : KayitServisi<OrtamOlcumu>
{
    protected override Expression<Func<OrtamOlcumu, object?>>[] Iliskiler =>
    [
        o => o.Sera,
    ];
}

public class HasatServisi : KayitServisi<Hasat>
{
    protected override Expression<Func<Hasat, object?>>[] Iliskiler =>
    [
        h => h.Ekim.Sera,
        h => h.Ekim.BitkiTuru,
    ];
}
