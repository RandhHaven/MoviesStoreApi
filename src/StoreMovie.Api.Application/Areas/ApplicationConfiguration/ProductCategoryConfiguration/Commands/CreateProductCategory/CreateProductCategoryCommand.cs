using MediatR;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.ProductCategoryConfiguration.Commands.CreateProductCategory;
public sealed class CreateProductCategoryCommand : IRequest<Guid>
{
    public int Code { get; private set; }
    public string Description { get; set; }
}
