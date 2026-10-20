namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Catalog;

public class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.Property(g => g.Name).HasMaxLength(100).IsRequired();
        builder.Property(g => g.Description).HasMaxLength(500);

        builder.HasIndex(g => g.Name).IsUnique();
    }
}

public class ContentGenreConfiguration : IEntityTypeConfiguration<ContentGenre>
{
    public void Configure(EntityTypeBuilder<ContentGenre> builder)
    {
        builder.HasKey(cg => new { cg.ContentId, cg.GenreId });

        builder.HasOne(cg => cg.Content)
            .WithMany(c => c.Genres)
            .HasForeignKey(cg => cg.ContentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cg => cg.Genre)
            .WithMany(g => g.Contents)
            .HasForeignKey(cg => cg.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
