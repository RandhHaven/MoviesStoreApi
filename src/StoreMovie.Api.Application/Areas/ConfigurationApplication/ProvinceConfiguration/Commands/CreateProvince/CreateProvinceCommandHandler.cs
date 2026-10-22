using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Areas.PromotionApplication.Commands.CreatePromotion;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProvinceConfiguration.Commands.CreateProvince;

internal class CreateProvinceCommandHandler : IRequestHandler<CreateProvinceCommand, Guid>
{
    #region Properties
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreatePromotionCommandHandler> _logger;
    #endregion

    #region Builds
    public CreateProvinceCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<CreatePromotionCommandHandler> logger)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    #endregion

    #region Methods
    public async Task<Guid> Handle(CreateProvinceCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entityDto = new ProvinceDto
            {
                Description = request.Description,
                Code = request.Code,
                Country = request.Country,
                CountryCode = request.Countrycode
            };
            var entity = this._mapper.Map<Province>(entityDto);
            this._context.Provinces.Add(entity);
            await this._context.SaveChangesAsync(cancellationToken);
            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
        }
        return Guid.Empty;
    }
    #endregion
}