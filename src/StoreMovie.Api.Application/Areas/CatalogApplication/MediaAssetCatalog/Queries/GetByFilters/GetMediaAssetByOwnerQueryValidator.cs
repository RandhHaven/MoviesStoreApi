using FluentValidation;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Queries.GetByFilters;

public sealed class GetMediaAssetByOwnerQueryValidator : AbstractValidator<GetMediaAssetByOwnerQuery>
{
    public GetMediaAssetByOwnerQueryValidator()
    {
        RuleFor(v => v)
            .Must(v => v.ContentId.HasValue ^ v.EpisodeId.HasValue)
            .WithName("Owner")
            .WithMessage("Specify either a movie (ContentId) or an episode (EpisodeId), not both.");
    }
}
