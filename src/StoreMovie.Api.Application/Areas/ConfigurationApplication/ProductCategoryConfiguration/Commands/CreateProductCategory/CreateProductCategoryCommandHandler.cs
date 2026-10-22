using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProductCategoryConfiguration.Commands.CreateProductCategory;
public sealed class CreateProductCategoryCommandHandler : IRequestHandler<CreateProductCategoryCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateProductCategoryCommand> _logger;

    /// <summary>
    /// CreateBankCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <param name="logger"></param>
    public CreateProductCategoryCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<CreateProductCategoryCommand> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entityDto = new ProductCategoryDto
            {
                Description = request.Description,
                Code = request.Code
            };
            var productCategoryEntity = _mapper.Map<ProductCategory>(entityDto);
            _context.ProductCategories.Add(productCategoryEntity);
            await _context.SaveChangesAsync(cancellationToken);
            return productCategoryEntity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
        }

        return Guid.Empty;
    }
}