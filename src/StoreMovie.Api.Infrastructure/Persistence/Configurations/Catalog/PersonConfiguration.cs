namespace StoreMovie.Api.Infrastructure.Persistence.Configurations.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreMovie.Api.Domain.Entities.Catalog;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("People");

        builder.Property(p => p.FullName).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Biography).HasMaxLength(4000);
        builder.Property(p => p.PhotoUrl).HasMaxLength(1000);

        builder.HasIndex(p => p.FullName);
    }
}

public class ContentCreditConfiguration : IEntityTypeConfiguration<ContentCredit>
{
    public void Configure(EntityTypeBuilder<ContentCredit> builder)
    {
        builder.Property(cc => cc.CharacterName).HasMaxLength(200);

        builder.HasIndex(cc => new { cc.ContentId, cc.PersonId, cc.Role }).IsUnique();

        builder.HasOne(cc => cc.Content)
            .WithMany(c => c.Credits)
            .HasForeignKey(cc => cc.ContentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(cc => cc.Person)
            .WithMany(p => p.Credits)
            .HasForeignKey(cc => cc.PersonId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
