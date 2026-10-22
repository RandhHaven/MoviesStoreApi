namespace StoreMovie.Api.Application.Areas.PromotionApplication.Commands.UpdatePromotionValidityDate;

using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;

public sealed class UpdatePromotionValidityDateCommand : IRequest<PromotionDto>
{
    public Guid Id { get; set; }
    public DateTime? InitDate { get; set; }
    public DateTime? EndDate { get; set; }
}
