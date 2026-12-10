using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class BiathlonRaceResultConfiguration : IEntityTypeConfiguration<BiathlonRaceResult>
{
    public void Configure(EntityTypeBuilder<BiathlonRaceResult> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasOne(e => e.RaceResult)
            .WithOne(r => r.BiathlonResult)
            .HasForeignKey<BiathlonRaceResult>(e => e.RaceResultId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
