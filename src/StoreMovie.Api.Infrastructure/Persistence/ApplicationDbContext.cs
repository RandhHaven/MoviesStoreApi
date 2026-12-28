namespace StoreMovie.Api.Infrastructure.Persistence;

using System.Reflection;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Entities;
using StoreMovie.Api.Infrastructure.Identity;
using Duende.IdentityServer.EntityFramework.Options;
using Microsoft.AspNetCore.ApiAuthorization.IdentityServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Entities.Users;

public class ApplicationDbContext : ApiAuthorizationDbContext<ApplicationUser>, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;
    private readonly IDomainEventService _domainEventService;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        IOptions<OperationalStoreOptions> operationalStoreOptions,
        ICurrentUserService currentUserService,
        IDomainEventService domainEventService,
        IDateTime dateTime) : base(options, operationalStoreOptions)
    {
        _currentUserService = currentUserService;
        _domainEventService = domainEventService;
        _dateTime = dateTime;
    }

    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromotionConfigure> PromotionConfigures => Set<PromotionConfigure>();
    public DbSet<MethodPayment> MethodPayments => Set<MethodPayment>();
    public DbSet<Bank> Banks => Set<Bank>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Province> Provinces => Set<Province>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Locality> Localities => Set<Locality>();
    public DbSet<User> DbUsers => Set<User>();
    public DbSet<Content> Contents => Set<Content>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Series> Series => Set<Series>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<ContentGenre> ContentGenres => Set<ContentGenre>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<ContentCredit> ContentCredits => Set<ContentCredit>();
    public DbSet<MediaAsset> MediaAssets => Set<MediaAsset>();
    public DbSet<AccountProfile> Profiles => Set<AccountProfile>();
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
    public DbSet<WatchProgress> WatchProgresses => Set<WatchProgress>();
    public DbSet<ContentRating> ContentRatings => Set<ContentRating>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Payment> Payments => Set<Payment>();
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedByUserId = _currentUserService.UserId;
                    entry.Entity.DateCreated = _dateTime.Now;
                    break;

                case EntityState.Modified:
                    entry.Entity.LastModifiedByUserId = _currentUserService.UserId;
                    entry.Entity.LastDateModified = _dateTime.Now;
                    break;
            }
        }

        var events = ChangeTracker.Entries<IHasDomainEvent>()
                .Select(x => x.Entity.DomainEvents)
                .SelectMany(x => x)
                .Where(domainEvent => !domainEvent.IsPublished)
                .ToArray();

        var result = await base.SaveChangesAsync(cancellationToken);

        await DispatchEvents(events);

        return result;
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        builder.Entity<Promotion>().HasKey(x => x.Id);
        builder.Entity<Promotion>().ToTable("Promotions");
        
        base.OnModelCreating(builder);
    }

    private async Task DispatchEvents(DomainEvent[] events)
    {
        foreach (var @event in events)
        {
            @event.IsPublished = true;
            await _domainEventService.Publish(@event);
        }
    }
}