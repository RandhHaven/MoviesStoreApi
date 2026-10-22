using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Catalog;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.UpdateContentPublished;

public sealed class UpdateContentPublishedCommandValidator : AbstractValidator<UpdateContentPublishedCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateContentPublishedCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Id)
            .MustAsync(BeReadyToPublish)
            .WithMessage("A movie needs an active video and a series needs at least one episode before being published.")
            .When(v => v.Published);
    }

    /// <summary>
    /// Una película se puede publicar si tiene un video activo; una serie, si tiene al menos un episodio.
    /// Si el contenido no existe se deja pasar para que el handler devuelva 404.
    /// </summary>
    private async Task<bool> BeReadyToPublish(Guid id, CancellationToken cancellationToken)
    {
        var contentType = await _context.Contents
            .Where(c => c.Id == id)
            .Select(c => (ContentType?)c.ContentType)
            .SingleOrDefaultAsync(cancellationToken);

        return contentType switch
        {
            ContentType.Movie => await _context.MediaAssets.AnyAsync(
                m => m.ContentId == id && m.AssetType == MediaAssetType.Video && m.Active, cancellationToken),
            ContentType.Series => await _context.Episodes.AnyAsync(
                e => e.Season.SeriesId == id, cancellationToken),
            _ => true
        };
    }
}
