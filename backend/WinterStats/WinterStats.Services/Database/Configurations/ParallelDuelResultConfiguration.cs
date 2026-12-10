using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class ParallelDuelResultConfiguration : IEntityTypeConfiguration<ParallelDuelResult>
{
    public void Configure(EntityTypeBuilder<ParallelDuelResult> builder)
    {
        builder.HasKey(e => e.Id);

        builder.HasOne(e => e.RaceRound)
            .WithMany()
            .HasForeignKey(e => e.RaceRoundId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.AthleteA)
            .WithMany()
            .HasForeignKey(e => e.AthleteAId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.AthleteB)
            .WithMany()
            .HasForeignKey(e => e.AthleteBId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Winner)
            .WithMany()
            .HasForeignKey(e => e.WinnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
