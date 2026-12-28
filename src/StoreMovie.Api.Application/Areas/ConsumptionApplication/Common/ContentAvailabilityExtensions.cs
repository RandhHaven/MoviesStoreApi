using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Entities.Consumption;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.Common;

/// <summary>
/// Regla de disponibilidad para un perfil (RN-06): contenido publicado cuya clasificación no supera la del perfil.
/// </summary>
public static class ContentAvailabilityExtensions
{
    public const string ContentEntityName = "Content";
    public const string NotAvailableForProfileMessage = "The content is not available for the profile's age rating.";
    public const string EpisodeRequiredMessage = "A series is played by episode (EpisodeId).";

    public static IQueryable<Content> AvailableFor(this IQueryable<Content> query, AccountProfile profile)
    {
        var maxAgeRating = profile.MaxAgeRating;

        return query.Where(c => c.Published && c.AgeRating <= maxAgeRating);
    }

    /// <summary>
    /// Contenido disponible para el perfil. Uno inexistente o sin publicar responde 404, igual que en el catálogo
    /// para quien no lo administra; uno publicado pero con clasificación mayor que la del perfil, 400.
    /// </summary>
    public static async Task<Content> GetAvailableContentAsync(
        this IApplicationDbContext context,
        AccountProfile profile,
        Guid contentId,
        CancellationToken cancellationToken)
    {
        var content = await context.Contents
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.Id == contentId && c.Published, cancellationToken)
            ?? throw new NotFoundException(ContentEntityName, contentId);

        if (content.AgeRating > profile.MaxAgeRating)
        {
            throw new ValidationException(new[] { new ValidationFailure("ContentId", NotAvailableForProfileMessage) });
        }

        return content;
    }

    /// <summary>
    /// Contenido disponible de lo que se reproduce: la película indicada o, si se indicó un episodio, su serie.
    /// Una serie sin episodio responde 400.
    /// </summary>
    public static async Task<Content> GetPlayableContentAsync(
        this IApplicationDbContext context,
        AccountProfile profile,
        Guid? contentId,
        Guid? episodeId,
        CancellationToken cancellationToken)
    {
        if (episodeId is not null)
        {
            contentId = await context.Episodes
                .Where(e => e.Id == episodeId)
                .Select(e => (Guid?)e.Season.SeriesId)
                .SingleOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(nameof(Episode), episodeId);
        }

        var content = await context.GetAvailableContentAsync(profile, contentId!.Value, cancellationToken);

        if (episodeId is null && content.ContentType == ContentType.Series)
        {
            throw new ValidationException(new[] { new ValidationFailure("EpisodeId", EpisodeRequiredMessage) });
        }

        return content;
    }
}
