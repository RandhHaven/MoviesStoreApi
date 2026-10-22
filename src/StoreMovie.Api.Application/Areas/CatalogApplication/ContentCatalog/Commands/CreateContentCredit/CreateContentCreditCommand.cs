using MediatR;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.ContentCatalog.Commands.CreateContentCredit;

[Authorize(Roles = Roles.Administrator)]
public sealed class CreateContentCreditCommand : IRequest<Guid>
{
    public Guid ContentId { get; set; }
    public Guid PersonId { get; set; }
    public CreditRole Role { get; set; }
    public string? CharacterName { get; set; }
    public int Order { get; set; }
}
