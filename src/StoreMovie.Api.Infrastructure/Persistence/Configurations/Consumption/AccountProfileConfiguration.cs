namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Consumption;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Api.Infrastructure.Identity;

public class AccountProfileConfiguration : IEntityTypeConfiguration<AccountProfile>
{
    public const int NameMaxLength = 50;

    public void Configure(EntityTypeBuilder<AccountProfile> builder)
    {
        builder.ToTable("Profiles");

        builder.Property(p => p.AccountId).HasMaxLength(450).IsRequired();
        builder.Property(p => p.Name).HasMaxLength(NameMaxLength).IsRequired();
        builder.Property(p => p.AvatarUrl).HasMaxLength(1000);
        builder.Property(p => p.Language).HasMaxLength(10);
        builder.Property(p => p.MaxAgeRating).HasDefaultValue(AgeRating.Plus18);

        // El dominio no conoce ApplicationUser: la relación con la cuenta se declara solo aquí.
        // Al borrar la cuenta se borran sus perfiles y, en cascada, todo lo de cada perfil.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => new { p.AccountId, p.Name }).IsUnique();
    }
}
