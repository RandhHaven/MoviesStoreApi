namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Commerce;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Infrastructure.Identity;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.Property(s => s.AccountId).HasMaxLength(450).IsRequired();

        // El dominio no conoce ApplicationUser: la relación con la cuenta se declara solo aquí.
        // Restrict: una cuenta con suscripciones no se borra, para no perder el historial comercial.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(s => s.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Plan)
            .WithMany()
            .HasForeignKey(s => s.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Dos renovaciones simultáneas no pueden partir del mismo fin de período: la segunda vuelve a leerlo.
        builder.Property(s => s.CurrentPeriodEnd).IsConcurrencyToken();

        // Suscripción vigente de la cuenta.
        builder.HasIndex(s => new { s.AccountId, s.CurrentPeriodEnd });

        // Impide dos altas simultáneas de la misma cuenta (RN-14). StartDate se guarda sin hora, y una suscripción
        // nueva solo puede empezar después de que venza la anterior, así que nunca comparten fecha de inicio.
        builder.HasIndex(s => new { s.AccountId, s.StartDate }).IsUnique();
    }
}
