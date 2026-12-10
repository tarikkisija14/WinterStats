using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class NordicCombinedRaceResultConfiguration : IEntityTypeConfiguration<NordicCombinedRaceResult>
{
    public void Configure(EntityTypeBuilder<NordicCombinedRaceResult> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TotalJumpPoints).HasPrecision(8, 1);

        builder.HasOne(e => e.RaceResult)
            .WithOne(r => r.NordicCombinedResult)
            .HasForeignKey<NordicCombinedRaceResult>(e => e.RaceResultId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
