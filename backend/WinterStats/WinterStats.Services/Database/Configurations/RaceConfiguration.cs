using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class RaceConfiguration : IEntityTypeConfiguration<Race>
{
    public void Configure(EntityTypeBuilder<Race> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Notes).HasMaxLength(1000);

        builder.HasOne(e => e.CompetitionEdition)
            .WithMany(c => c.Races)
            .HasForeignKey(e => e.CompetitionEditionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.AgeCategory)
            .WithMany(a => a.Races)
            .HasForeignKey(e => e.AgeCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.DataSource)
            .WithMany()
            .HasForeignKey(e => e.DataSourceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
