namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotionValidityDate;

using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto;

public sealed class UpdatePromotionValidityDateCommand : IRequest<PromotionDto>
{
    public Guid Id { get; private set; }
    public DateTime? FechaInicio { get; private set; }
    public DateTime? FechaFin { get; private set; }
}