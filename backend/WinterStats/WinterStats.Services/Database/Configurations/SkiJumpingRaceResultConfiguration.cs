using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class SkiJumpingRaceResultConfiguration : IEntityTypeConfiguration<SkiJumpingRaceResult>
{
    public void Configure(EntityTypeBuilder<SkiJumpingRaceResult> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TotalPoints).HasPrecision(8, 1);

        builder.HasOne(e => e.RaceResult)
            .WithOne(r => r.SkiJumpingResult)
            .HasForeignKey<SkiJumpingRaceResult>(e => e.RaceResultId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
