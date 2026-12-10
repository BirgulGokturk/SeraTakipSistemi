using Microsoft.EntityFrameworkCore;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;

namespace SeraTakip.DataAccess.Context;

public class SeraTakipDbContext : DbContext
{
    public SeraTakipDbContext()
    {
    }

    public SeraTakipDbContext(DbContextOptions<SeraTakipDbContext> options) : base(options)
    {
    }

    public DbSet<Sera> Seralar => Set<Sera>();
    public DbSet<BitkiTuru> BitkiTurleri => Set<BitkiTuru>();
    public DbSet<Ekim> Ekimler => Set<Ekim>();
    public DbSet<BakimTuru> BakimTurleri => Set<BakimTuru>();
    public DbSet<BakimKaydi> BakimKayitlari => Set<BakimKaydi>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Malzeme> Malzemeler => Set<Malzeme>();
    public DbSet<OrtamOlcumu> OrtamOlcumleri => Set<OrtamOlcumu>();
    public DbSet<Hasat> Hasatlar => Set<Hasat>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            VeritabaniAyarlari.KlasoruOlustur();
            optionsBuilder.UseSqlite(VeritabaniAyarlari.BaglantiCumlesi);
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite'ta decimal türü yok; sıralama ve toplama yapılabilsin diye REAL olarak saklıyoruz.
        configurationBuilder.Properties<decimal>().HaveConversion<double>();

        // Enum'lar veritabanında okunabilir olsun diye metin olarak saklanır (ör. "Planlandi").
        configurationBuilder.Properties<SeraTipi>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<BitkiKategorisi>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<EkimDurumu>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<BakimDurumu>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<MalzemeTuru>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<KaliteSinifi>().HaveConversion<string>().HaveMaxLength(20);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration sınıflarını uygular.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SeraTakipDbContext).Assembly);
    }
}
