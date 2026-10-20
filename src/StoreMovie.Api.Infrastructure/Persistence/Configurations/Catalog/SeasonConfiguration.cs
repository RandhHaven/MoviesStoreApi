namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Catalog;

public class SeasonConfiguration : IEntityTypeConfiguration<Season>
{
    public void Configure(EntityTypeBuilder<Season> builder)
    {
        builder.Property(s => s.Title).HasMaxLength(200);
        builder.Property(s => s.Synopsis).HasMaxLength(4000);

        builder.HasIndex(s => new { s.SeriesId, s.Number }).IsUnique();

        builder.HasMany(s => s.Episodes)
            .WithOne(e => e.Season)
            .HasForeignKey(e => e.SeasonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class EpisodeConfiguration : IEntityTypeConfiguration<Episode>
{
    public void Configure(EntityTypeBuilder<Episode> builder)
    {
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Synopsis).HasMaxLength(4000);
        builder.Property(e => e.ThumbnailUrl).HasMaxLength(1000);

        builder.HasIndex(e => new { e.SeasonId, e.Number }).IsUnique();
    }
}
