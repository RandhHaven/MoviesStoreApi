using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Dto;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Queries.GetPlanQuote;

/// <summary>
/// Precio de un período del plan con la mejor promoción vigente. No reserva el precio.
/// </summary>
[Authorize(Roles = Roles.Consumer)]
public sealed class GetPlanQuoteQuery : IRequest<PaymentQuoteDto>, IPaymentCommand
{
    public Guid PlanId { get; set; }

    /// <summary>Código del medio de pago.</summary>
    public string PaymentMethod { get; set; } = string.Empty;

    /// <summary>Código del banco (opcional).</summary>
    public string? Bank { get; set; }
    public int Dues { get; set; } = 1;
}
