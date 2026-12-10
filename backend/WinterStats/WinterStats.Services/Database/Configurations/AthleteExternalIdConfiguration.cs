using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WinterStats.Services.Database.Entities;

namespace WinterStats.Services.Database.Configurations;

public class AthleteExternalIdConfiguration : IEntityTypeConfiguration<AthleteExternalId>
{
    public void Configure(EntityTypeBuilder<AthleteExternalId> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.ExternalId).HasMaxLength(100).IsRequired();
        builder.HasIndex(e => new { e.Provider, e.ExternalId }).IsUnique();

        builder.HasOne(e => e.Athlete)
            .WithMany(a => a.ExternalIds)
            .HasForeignKey(e => e.AthleteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
