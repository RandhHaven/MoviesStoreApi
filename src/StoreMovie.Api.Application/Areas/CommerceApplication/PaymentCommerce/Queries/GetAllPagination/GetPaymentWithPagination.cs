using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Dto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetAllPagination;

/// <summary>
/// Pagos de todas las cuentas, los últimos primero. Las fechas se comparan por día e incluyen ambos extremos.
/// </summary>
[Authorize(Roles = Roles.Administrator)]
public sealed class GetPaymentWithPagination : IRequest<PaginatedList<PaymentDto>>
{
    public PaymentStatus? Status { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? AccountId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
