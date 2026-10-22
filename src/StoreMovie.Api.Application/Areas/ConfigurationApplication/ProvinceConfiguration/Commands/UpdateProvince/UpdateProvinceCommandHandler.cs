using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProvinceConfiguration.Commands.UpdateProvince;
internal class UpdateProvinceCommandHandler : IRequestHandler<UpdateProvinceCommand, ProvinceDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    /// <summary>
    /// UpdateProvinceCommandHandler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public UpdateProvinceCommandHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Update Province
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public async Task<ProvinceDto> Handle(UpdateProvinceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Provinces
                .FindAsync(new object[] { request.Code }, cancellationToken);

        if (Equals(entity, null))
        {
            throw new NotFoundException($"Error Modify Province: {nameof(ProvinceDto)}, {request.Code}");
        }

        entity.Description = request.Description;

        await _context.SaveChangesAsync(cancellationToken);
        var entityDto = _mapper.Map<ProvinceDto>(entity);

        return entityDto;
    }
}
