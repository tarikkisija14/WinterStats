using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Abbreviation).HasMaxLength(10);
        builder.Property(e => e.SponsorName).HasMaxLength(200);

        builder.HasOne(e => e.Country)
            .WithMany(c => c.Teams)
            .HasForeignKey(e => e.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Discipline)
            .WithMany()
            .HasForeignKey(e => e.DisciplineId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
