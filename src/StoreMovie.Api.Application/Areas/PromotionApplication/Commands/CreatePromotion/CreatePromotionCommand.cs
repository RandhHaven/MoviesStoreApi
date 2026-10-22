using MediatR;

namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;

/// <summary>
/// Crea la cabecera de una promoción. Medios de pago, bancos, categorías, cuotas y descuentos
/// pertenecen a PromotionConfigure y se cargan aparte.
/// </summary>
public class CreatePromotionCommand : IRequest<Guid>
{
    public int Code { get; set; }
    public string PromotionName { get; set; } = string.Empty;
    public DateTime? InitDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool Active { get; set; }
}
