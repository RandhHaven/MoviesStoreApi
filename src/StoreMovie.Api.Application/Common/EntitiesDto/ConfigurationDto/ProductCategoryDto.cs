using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
internal class ProductCategoryDto : IMapFrom<ProductCategory>
{
    public int Id { get; private set; }
    public string Description { get; set; }
}
