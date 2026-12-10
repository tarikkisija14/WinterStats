using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.IocCode).HasMaxLength(3).IsRequired();
        builder.Property(e => e.Iso2Code).HasMaxLength(2).IsRequired();
        builder.Property(e => e.Iso3Code).HasMaxLength(3).IsRequired();
        builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        builder.Property(e => e.FlagUrl).HasMaxLength(500);
        builder.HasIndex(e => e.IocCode).IsUnique();
        builder.HasIndex(e => e.Iso2Code).IsUnique();
        builder.HasIndex(e => e.Iso3Code).IsUnique();
    }
}
