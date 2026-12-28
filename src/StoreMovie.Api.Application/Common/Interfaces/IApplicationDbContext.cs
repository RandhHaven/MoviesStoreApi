namespace StoreMovie.Api.Application.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Entities.Users;

public interface IApplicationDbContext
{
    DbSet<Promotion> Promotions { get; }
    DbSet<Bank> Banks { get; }
    DbSet<Province> Provinces { get; }
    DbSet<MethodPayment> MethodPayments { get; }
    DbSet<PromotionConfigure> PromotionConfigures { get; }
    DbSet<ProductCategory> ProductCategories { get; }
    DbSet<Country> Countries { get; }
    DbSet<Locality> Localities { get; }
    DbSet<User> DbUsers { get; }
    DbSet<Content> Contents { get; }
    DbSet<Movie> Movies { get; }
    DbSet<Series> Series { get; }
    DbSet<Season> Seasons { get; }
    DbSet<Episode> Episodes { get; }
    DbSet<Genre> Genres { get; }
    DbSet<ContentGenre> ContentGenres { get; }
    DbSet<Person> People { get; }
    DbSet<ContentCredit> ContentCredits { get; }
    DbSet<MediaAsset> MediaAssets { get; }
    DbSet<AccountProfile> Profiles { get; }
    DbSet<WatchlistItem> WatchlistItems { get; }
    DbSet<WatchProgress> WatchProgresses { get; }
    DbSet<ContentRating> ContentRatings { get; }
    DbSet<SubscriptionPlan> SubscriptionPlans { get; }
    DbSet<Subscription> Subscriptions { get; }
    DbSet<Payment> Payments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}