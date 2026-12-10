using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class RaceResultConfiguration : IEntityTypeConfiguration<RaceResult>
{
    public void Configure(EntityTypeBuilder<RaceResult> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Points).HasPrecision(8, 3);

        builder.HasOne(e => e.Race)
            .WithMany(r => r.Results)
            .HasForeignKey(e => e.RaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Athlete)
            .WithMany(a => a.RaceResults)
            .HasForeignKey(e => e.AthleteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.RaceId, e.AthleteId }).IsUnique();
    }
}
