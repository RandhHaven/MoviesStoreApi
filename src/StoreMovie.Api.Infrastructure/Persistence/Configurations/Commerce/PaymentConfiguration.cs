namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Commerce;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Infrastructure.Identity;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(p => p.AccountId).HasMaxLength(450).IsRequired();
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.DiscountPercentage).HasPrecision(5, 2);
        builder.Property(p => p.DiscountAmount).HasPrecision(18, 2);
        builder.Property(p => p.InterestPercentage).HasPrecision(5, 2);
        builder.Property(p => p.InterestAmount).HasPrecision(18, 2);
        builder.Property(p => p.Total).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();
        builder.Property(p => p.GatewayReference).HasMaxLength(100);

        // Restrict en todas las relaciones, para conservar el historial de pagos. La excepción es la línea
        // de promoción: se puede borrar porque el pago ya guarda los importes aplicados.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(p => p.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Subscription)
            .WithMany(s => s.Payments)
            .HasForeignKey(p => p.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Plan)
            .WithMany()
            .HasForeignKey(p => p.PlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.MethodPayment)
            .WithMany()
            .HasForeignKey(p => p.MethodPaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Bank)
            .WithMany()
            .HasForeignKey(p => p.BankId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.PromotionConfigure)
            .WithMany()
            .HasForeignKey(p => p.PromotionConfigureId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(p => new { p.AccountId, p.DateCreated });
        builder.HasIndex(p => p.Status);
    }
}
