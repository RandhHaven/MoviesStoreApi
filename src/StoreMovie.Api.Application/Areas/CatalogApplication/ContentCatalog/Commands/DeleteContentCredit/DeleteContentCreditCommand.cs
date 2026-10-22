using MediatR;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.DeleteContentCredit;

[Authorize(Roles = Roles.Administrator)]
public sealed class DeleteContentCreditCommand : IRequest<Guid>
{
    public Guid ContentId { get; set; }
    public Guid Id { get; set; }
}
