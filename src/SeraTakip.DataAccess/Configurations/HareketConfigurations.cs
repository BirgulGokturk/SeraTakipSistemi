using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeraTakip.Entities.Concrete;

namespace SeraTakip.DataAccess.Configurations;

// Hareket (işlem) tabloları ve ilişkileri: Ekim, BakimKaydi, OrtamOlcumu, Hasat

internal class EkimConfiguration : IEntityTypeConfiguration<Ekim>
{
    public void Configure(EntityTypeBuilder<Ekim> builder)
    {
        builder.Property(e => e.Notlar).HasMaxLength(500);
        builder.HasIndex(e => e.EkimTarihi);

        // Ekimi olan bir sera veya bitki türü silinemez.
        builder.HasOne(e => e.Sera)
            .WithMany(s => s.Ekimler)
            .HasForeignKey(e => e.SeraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.BitkiTuru)
            .WithMany(b => b.Ekimler)
            .HasForeignKey(e => e.BitkiTuruId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal class BakimKaydiConfiguration : IEntityTypeConfiguration<BakimKaydi>
{
    public void Configure(EntityTypeBuilder<BakimKaydi> builder)
    {
        builder.Property(b => b.Aciklama).HasMaxLength(500);
        builder.HasIndex(b => b.PlanlananTarih);
        builder.HasIndex(b => b.Durum);

        // Ekim silinirse ona ait bakım kayıtları da silinir.
        builder.HasOne(b => b.Ekim)
            .WithMany(e => e.BakimKayitlari)
            .HasForeignKey(b => b.EkimId)
            .OnDelete(DeleteBehavior.Cascade);

        // Kullanılan bir bakım türü silinemez.
        builder.HasOne(b => b.BakimTuru)
            .WithMany(t => t.BakimKayitlari)
            .HasForeignKey(b => b.BakimTuruId)
            .OnDelete(DeleteBehavior.Restrict);

        // Personel veya malzeme silinirse kayıt kalır, bağlantı boşaltılır.
        builder.HasOne(b => b.Personel)
            .WithMany(p => p.BakimKayitlari)
            .HasForeignKey(b => b.PersonelId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(b => b.Malzeme)
            .WithMany(m => m.BakimKayitlari)
            .HasForeignKey(b => b.MalzemeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal class OrtamOlcumuConfiguration : IEntityTypeConfiguration<OrtamOlcumu>
{
    public void Configure(EntityTypeBuilder<OrtamOlcumu> builder)
    {
        builder.HasIndex(o => new { o.SeraId, o.OlcumZamani });

        builder.HasOne(o => o.Sera)
            .WithMany(s => s.OrtamOlcumleri)
            .HasForeignKey(o => o.SeraId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal class HasatConfiguration : IEntityTypeConfiguration<Hasat>
{
    public void Configure(EntityTypeBuilder<Hasat> builder)
    {
        builder.Property(h => h.Notlar).HasMaxLength(500);

        builder.HasOne(h => h.Ekim)
            .WithMany(e => e.Hasatlar)
            .HasForeignKey(h => h.EkimId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
