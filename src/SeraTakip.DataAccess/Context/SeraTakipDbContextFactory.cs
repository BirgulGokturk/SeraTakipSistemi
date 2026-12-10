using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SeraTakip.DataAccess.Context;

/// <summary>
/// "dotnet ef migrations add ..." komutlarının DbContext'i oluşturabilmesi için kullanılır.
/// </summary>
public class SeraTakipDbContextFactory : IDesignTimeDbContextFactory<SeraTakipDbContext>
{
    public SeraTakipDbContext CreateDbContext(string[] args)
    {
        VeritabaniAyarlari.KlasoruOlustur();
        var options = new DbContextOptionsBuilder<SeraTakipDbContext>()
            .UseSqlite(VeritabaniAyarlari.BaglantiCumlesi)
            .Options;
        return new SeraTakipDbContext(options);
    }
}
