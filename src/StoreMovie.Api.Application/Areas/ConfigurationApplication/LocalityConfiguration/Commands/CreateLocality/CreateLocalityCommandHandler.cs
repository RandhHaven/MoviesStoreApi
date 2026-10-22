
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Configuration;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.LocalityConfiguration.Commands.CreateLocality;
public sealed class CreateLocalityCommandHandler : IRequestHandler<CreateLocalityCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateLocalityCommandHandler> _logger;

    /// <summary>
    /// CreateBankCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <param name="logger"></param>
    public CreateLocalityCommandHandler(IApplicationDbContext context, IMapper mapper, ILogger<CreateLocalityCommandHandler> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateLocalityCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var entityDto = new LocalityDto
            {
                Description = request.Description,
                Code = request.Code,
                CountryCode = request.CountryCode,
                ProvinceCode = request.ProvinceCode
            };
            var localityEntity = _mapper.Map<Locality>(entityDto);
            _context.Localities.Add(localityEntity);
            await _context.SaveChangesAsync(cancellationToken);
            return localityEntity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message, ex);
        }

        return Guid.Empty;
    }
}