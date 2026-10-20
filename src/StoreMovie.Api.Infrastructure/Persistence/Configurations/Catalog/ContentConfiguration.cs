namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;

public class ContentConfiguration : IEntityTypeConfiguration<Content>
{
    public void Configure(EntityTypeBuilder<Content> builder)
    {
        builder.ToTable("Contents");

        builder.HasDiscriminator(c => c.ContentType)
            .HasValue<Movie>(ContentType.Movie)
            .HasValue<Series>(ContentType.Series);

        builder.Property(c => c.Title).HasMaxLength(200).IsRequired();
        builder.Property(c => c.OriginalTitle).HasMaxLength(200);
        builder.Property(c => c.Synopsis).HasMaxLength(4000);
        builder.Property(c => c.OriginalLanguage).HasMaxLength(10);
        builder.Property(c => c.PosterUrl).HasMaxLength(1000);
        builder.Property(c => c.BackdropUrl).HasMaxLength(1000);
        builder.Property(c => c.TrailerUrl).HasMaxLength(1000);

        builder.HasOne(c => c.Country)
            .WithMany()
            .HasForeignKey(c => c.CountryId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(c => c.Title);
        builder.HasIndex(c => new { c.ContentType, c.Published });
    }
}

public class SeriesConfiguration : IEntityTypeConfiguration<Series>
{
    public void Configure(EntityTypeBuilder<Series> builder)
    {
        builder.HasMany(s => s.Seasons)
            .WithOne(s => s.Series)
            .HasForeignKey(s => s.SeriesId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
