using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class RaceBiathlonMetadataConfiguration : IEntityTypeConfiguration<RaceBiathlonMetadata>
{
    public void Configure(EntityTypeBuilder<RaceBiathlonMetadata> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasOne(e => e.Race)
            .WithOne(r => r.BiathlonMetadata)
            .HasForeignKey<RaceBiathlonMetadata>(e => e.RaceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.PursuitSourceRace)
            .WithMany()
            .HasForeignKey(e => e.PursuitSourceRaceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
