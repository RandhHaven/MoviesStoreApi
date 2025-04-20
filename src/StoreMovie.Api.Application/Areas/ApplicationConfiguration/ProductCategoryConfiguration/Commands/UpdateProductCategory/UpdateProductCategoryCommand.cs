using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.ProductCategoryConfiguration.Commands.UpdateProductCategory;
public class UpdateProductCategoryCommand : IRequest<ProductCategoryDto>
{
    public int Code { get; set; }
    public string Description { get; set; }
}