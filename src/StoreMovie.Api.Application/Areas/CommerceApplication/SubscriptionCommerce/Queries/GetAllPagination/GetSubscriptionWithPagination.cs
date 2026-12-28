using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Queries.GetAllPagination;

[Authorize(Roles = Roles.Administrator)]
public sealed class GetSubscriptionWithPagination : IRequest<PaginatedList<SubscriptionDto>>
{
    /// <summary>Busca en el correo y en el nombre de usuario de la cuenta.</summary>
    public string? Search { get; set; }
    public Guid? PlanId { get; set; }
    public bool OnlyCurrent { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
