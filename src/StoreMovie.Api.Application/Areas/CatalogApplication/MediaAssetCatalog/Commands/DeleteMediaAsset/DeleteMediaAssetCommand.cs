using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.MediaAssetCatalog.Commands.DeleteMediaAsset;

[Authorize(Roles = Roles.Administrator)]
public sealed class DeleteMediaAssetCommand : IRequest<Guid>
{
    public Guid Id { get; set; }
}
