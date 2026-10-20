namespace StoreMovie.Api.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Entities.Users;

public interface IApplicationDbContext
{
    DbSet<Promotion> Promotions { get; }
    DbSet<Bank> Banks { get; }
    DbSet<Province> Provinces { get; }
    DbSet<MethodPayment> MethodPayments { get; }
    DbSet<PromotionConfigure> PromotionConfigures { get; }
    DbSet<ProductCategory> ProductCategorys { get; }
    DbSet<Country> Countries { get; }
    DbSet<Locality> Localitys { get; }
    DbSet<User> DbUsers { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}