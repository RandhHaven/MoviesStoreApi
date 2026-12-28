namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Consumption;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Consumption;

public class WatchlistItemConfiguration : IEntityTypeConfiguration<WatchlistItem>
{
    public void Configure(EntityTypeBuilder<WatchlistItem> builder)
    {
        builder.HasKey(w => new { w.ProfileId, w.ContentId });

        builder.HasOne(w => w.Profile)
            .WithMany(p => p.Watchlist)
            .HasForeignKey(w => w.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(w => w.Content)
            .WithMany()
            .HasForeignKey(w => w.ContentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
