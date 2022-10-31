namespace StoreMovie.Api.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Domain.Entities.Promotion;

public interface IApplicationDbContext
{
    DbSet<Promotion> Promotions { get; }
    //DbSet<PromotionConfigure> PromotionsConfigure { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}