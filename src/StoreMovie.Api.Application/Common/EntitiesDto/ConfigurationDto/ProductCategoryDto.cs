using System.ComponentModel.DataAnnotations;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
internal class ProductCategoryDto : IMapFrom<ProductCategory>
{
    [Required]
    public int code { get; private set; }
    public string Description { get; set; }
}
