namespace StoreMovie.Api.Infrastructure.Persistence.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities;

public class PromotionConfigureConfiguration : IEntityTypeConfiguration<PromotionConfigure>
{
    public void Configure(EntityTypeBuilder<PromotionConfigure> builder)
    {
        builder.HasOne(pc => pc.MeansPayment)
            .WithMany()
            .HasForeignKey(pc => pc.MeansPaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pc => pc.Bank)
            .WithMany()
            .HasForeignKey(pc => pc.BankId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pc => pc.ProductCategory)
            .WithMany()
            .HasForeignKey(pc => pc.ProductCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(pc => pc.ValorInteresCuotas).HasPrecision(18, 2);
        builder.Property(pc => pc.PorcentajeDeDescuento).HasPrecision(5, 2);
    }
}
