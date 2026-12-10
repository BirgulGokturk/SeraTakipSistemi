using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SeraTakip.Entities.Abstract;
using SeraTakip.Entities.Concrete;

namespace SeraTakip.DataAccess.Configurations;

// Tanım (sabit liste) tabloları: Sera, BitkiTuru, BakimTuru, Personel, Malzeme

internal class SeraConfiguration : IEntityTypeConfiguration<Sera>
{
    public void Configure(EntityTypeBuilder<Sera> builder)
    {
        builder.Property(s => s.Ad).HasMaxLength(AdliEntity.AdMaksimumUzunluk).IsRequired();
        builder.HasIndex(s => s.Ad).IsUnique();
        builder.Property(s => s.Konum).HasMaxLength(200);
    }
}

internal class BitkiTuruConfiguration : IEntityTypeConfiguration<BitkiTuru>
{
    public void Configure(EntityTypeBuilder<BitkiTuru> builder)
    {
        builder.Property(b => b.Ad).HasMaxLength(AdliEntity.AdMaksimumUzunluk).IsRequired();
        builder.HasIndex(b => b.Ad).IsUnique();
    }
}

internal class BakimTuruConfiguration : IEntityTypeConfiguration<BakimTuru>
{
    public void Configure(EntityTypeBuilder<BakimTuru> builder)
    {
        builder.Property(b => b.Ad).HasMaxLength(AdliEntity.AdMaksimumUzunluk).IsRequired();
        builder.HasIndex(b => b.Ad).IsUnique();
        builder.Property(b => b.Aciklama).HasMaxLength(300);
        builder.Property(b => b.RenkKodu).HasMaxLength(7).IsRequired();
    }
}

internal class PersonelConfiguration : IEntityTypeConfiguration<Personel>
{
    public void Configure(EntityTypeBuilder<Personel> builder)
    {
        builder.Property(p => p.AdSoyad).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Gorev).HasMaxLength(50);
        builder.Property(p => p.Telefon).HasMaxLength(20);
    }
}

internal class MalzemeConfiguration : IEntityTypeConfiguration<Malzeme>
{
    public void Configure(EntityTypeBuilder<Malzeme> builder)
    {
        builder.Property(m => m.Ad).HasMaxLength(AdliEntity.AdMaksimumUzunluk).IsRequired();
        builder.HasIndex(m => m.Ad).IsUnique();
        builder.Property(m => m.Birim).HasMaxLength(20).IsRequired();
    }
}
