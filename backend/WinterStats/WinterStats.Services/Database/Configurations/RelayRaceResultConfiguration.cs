using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class RelayRaceResultConfiguration : IEntityTypeConfiguration<RelayRaceResult>
{
    public void Configure(EntityTypeBuilder<RelayRaceResult> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Points).HasPrecision(8, 3);

        builder.HasOne(e => e.Race)
            .WithMany(r => r.RelayResults)
            .HasForeignKey(e => e.RaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Country)
            .WithMany()
            .HasForeignKey(e => e.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Team)
            .WithMany()
            .HasForeignKey(e => e.TeamId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
