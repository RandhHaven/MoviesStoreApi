namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto;

public sealed class GetPromotionValidityBySaleQuery : IRequest<GetQueryPromotionSaleDto>
{
    public string MediosDePago { get; set; }
    public string Banco { get; set; }
    public IList<string> CategoriasProductos { get; set; }
}