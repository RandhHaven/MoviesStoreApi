namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Commerce;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Commerce;

public class SubscriptionPlanConfiguration : IEntityTypeConfiguration<SubscriptionPlan>
{
    public void Configure(EntityTypeBuilder<SubscriptionPlan> builder)
    {
        builder.Property(p => p.Code).HasMaxLength(20).IsRequired();
        builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(3).IsRequired();

        builder.HasCheckConstraint("CK_SubscriptionPlans_Price", "[Price] > 0");
        builder.HasCheckConstraint("CK_SubscriptionPlans_BillingPeriodMonths", "[BillingPeriodMonths] IN (1, 3, 6, 12)");
        builder.HasCheckConstraint("CK_SubscriptionPlans_MaxProfiles", "[MaxProfiles] BETWEEN 1 AND 5");

        builder.HasOne(p => p.ProductCategory)
            .WithMany()
            .HasForeignKey(p => p.ProductCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.Code).IsUnique();
    }
}
