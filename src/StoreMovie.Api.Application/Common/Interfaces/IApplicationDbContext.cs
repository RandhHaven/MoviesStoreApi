namespace StoreMovie.Api.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Domain.Entities.Configuration;

public interface IApplicationDbContext
{
    DbSet<Promotion> Promotions { get; }
    //DbSet<PromotionConfigure> PromotionsConfigure { get; }
    DbSet<Bank> Banks { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}