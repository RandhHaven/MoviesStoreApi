namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Consumption;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Consumption;

public class ContentRatingConfiguration : IEntityTypeConfiguration<ContentRating>
{
    public const int ReviewMaxLength = 2000;

    public void Configure(EntityTypeBuilder<ContentRating> builder)
    {
        builder.Property(r => r.Review).HasMaxLength(ReviewMaxLength);

        builder.HasCheckConstraint("CK_ContentRatings_Score", "[Score] BETWEEN 1 AND 5");

        builder.HasOne(r => r.Profile)
            .WithMany(p => p.Ratings)
            .HasForeignKey(r => r.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Content)
            .WithMany()
            .HasForeignKey(r => r.ContentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.ProfileId, r.ContentId }).IsUnique();

        // Reseñas y promedio de un contenido.
        builder.HasIndex(r => r.ContentId);
    }
}
