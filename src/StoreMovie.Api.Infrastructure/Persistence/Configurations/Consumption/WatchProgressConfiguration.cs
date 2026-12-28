namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Consumption;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Consumption;

public class WatchProgressConfiguration : IEntityTypeConfiguration<WatchProgress>
{
    public void Configure(EntityTypeBuilder<WatchProgress> builder)
    {
        builder.HasCheckConstraint(
            "CK_WatchProgresses_Position",
            "[DurationSeconds] > 0 AND [PositionSeconds] >= 0 AND [PositionSeconds] <= [DurationSeconds]");

        builder.HasOne(w => w.Profile)
            .WithMany(p => p.WatchProgresses)
            .HasForeignKey(w => w.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(w => w.Content)
            .WithMany()
            .HasForeignKey(w => w.ContentId)
            .OnDelete(DeleteBehavior.Cascade);

        // SQL Server no admite dos caminos de cascada (Contents -> Seasons -> Episodes -> WatchProgresses
        // y Contents -> WatchProgresses), así que el borrado desde Episode lo resuelve EF en memoria,
        // igual que en MediaAsset. Los handlers que borran episodios, temporadas o series lo eliminan antes.
        builder.HasOne(w => w.Episode)
            .WithMany()
            .HasForeignKey(w => w.EpisodeId)
            .OnDelete(DeleteBehavior.ClientCascade);

        // Sin HasFilter(null) EF agrega "[EpisodeId] IS NOT NULL" y las películas quedarían sin control de duplicados.
        builder.HasIndex(w => new { w.ProfileId, w.ContentId, w.EpisodeId })
            .IsUnique()
            .HasFilter(null);

        // Seguir viendo: lo último reproducido por el perfil.
        builder.HasIndex(w => new { w.ProfileId, w.LastWatchedAt });
    }
}
