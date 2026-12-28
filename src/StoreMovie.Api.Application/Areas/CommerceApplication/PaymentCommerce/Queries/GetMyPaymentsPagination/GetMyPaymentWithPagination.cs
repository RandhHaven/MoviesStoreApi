using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Dto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetMyPaymentsPagination;

/// <summary>
/// Pagos de la cuenta autenticada, aprobados y rechazados, los últimos primero.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetMyPaymentWithPagination : IRequest<PaginatedList<PaymentDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
