namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Catalog;

public class MediaAssetConfiguration : IEntityTypeConfiguration<MediaAsset>
{
    public void Configure(EntityTypeBuilder<MediaAsset> builder)
    {
        builder.Property(m => m.Language).HasMaxLength(10);
        builder.Property(m => m.Url).HasMaxLength(1000).IsRequired();

        // Un asset es de una película o de un episodio, nunca de ambos ni de ninguno.
        builder.HasCheckConstraint(
            "CK_MediaAssets_Owner",
            "([ContentId] IS NOT NULL AND [EpisodeId] IS NULL) OR ([ContentId] IS NULL AND [EpisodeId] IS NOT NULL)");

        builder.HasOne(m => m.Content)
            .WithMany(c => c.MediaAssets)
            .HasForeignKey(m => m.ContentId)
            .OnDelete(DeleteBehavior.Cascade);

        // SQL Server no admite dos caminos de cascada (Contents -> Seasons -> Episodes -> MediaAssets
        // y Contents -> MediaAssets), así que el borrado desde Episode lo resuelve EF en memoria.
        builder.HasOne(m => m.Episode)
            .WithMany(e => e.MediaAssets)
            .HasForeignKey(m => m.EpisodeId)
            .OnDelete(DeleteBehavior.ClientCascade);
    }
}
