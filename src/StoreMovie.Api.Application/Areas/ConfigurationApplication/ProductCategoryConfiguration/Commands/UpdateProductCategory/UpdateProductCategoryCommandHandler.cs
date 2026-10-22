using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProductCategoryConfiguration.Commands.UpdateProductCategory;
internal class UpdateProductCategoryCommandHandler : IRequestHandler<UpdateProductCategoryCommand, ProductCategoryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    /// <summary>
    /// UpdateCountryCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public UpdateProductCategoryCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<ProductCategoryDto> Handle(UpdateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProductCategories
                .FindAsync(new object[] { request.Code }, cancellationToken);

        if (Equals(entity, null))
        {
            throw new NotFoundException($"Error Modify Product Categorys: {nameof(ProductCategoryDto)}, {request.Code}");
        }

        //entity.SetValorInteresCuotas(request.ValorInteresCuotas);
        //entity.SetActivo(request.Activo);

        await _context.SaveChangesAsync(cancellationToken);
        var entityDto = _mapper.Map<ProductCategoryDto>(entity);

        return entityDto;
    }
}
