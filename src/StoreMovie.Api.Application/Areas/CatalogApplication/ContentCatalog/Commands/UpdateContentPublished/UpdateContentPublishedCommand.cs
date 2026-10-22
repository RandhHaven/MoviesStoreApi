using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.UpdateContentPublished;

/// <summary>
/// Publica o retira del catálogo una película o serie.
/// </summary>
[Authorize(Roles = Roles.Administrator)]
public sealed class UpdateContentPublishedCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
    public bool Published { get; set; }
}
