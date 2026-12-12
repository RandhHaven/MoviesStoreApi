namespace StoreMovie.Api.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Enums;
using StoreMovie.Api.Infrastructure.Identity;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public const int StatusNoteMaxLength = 500;

    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        // Las cuentas que ya existen quedan activas al agregar la columna.
        builder.Property(u => u.Status)
            .HasDefaultValue(AccountStatus.Active)
            .IsRequired();

        builder.Property(u => u.StatusNote).HasMaxLength(StatusNoteMaxLength);
        builder.Property(u => u.StatusChangedBy).HasMaxLength(450);

        builder.HasIndex(u => u.Status);
    }
}
