using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class AlpineCombinedResultConfiguration : IEntityTypeConfiguration<AlpineCombinedResult>
{
    public void Configure(EntityTypeBuilder<AlpineCombinedResult> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasOne(e => e.RaceResult)
            .WithMany()
            .HasForeignKey(e => e.RaceResultId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.DownhillRaceResult)
            .WithMany()
            .HasForeignKey(e => e.DownhillRaceResultId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.SlalomRaceResult)
            .WithMany()
            .HasForeignKey(e => e.SlalomRaceResultId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
