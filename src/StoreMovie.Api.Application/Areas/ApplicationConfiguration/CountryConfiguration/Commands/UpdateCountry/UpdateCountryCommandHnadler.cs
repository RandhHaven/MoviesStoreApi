using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Areas.ApplicationConfiguration.CountryConfiguration.Commands.CreateCountry;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ApplicationConfiguration.CountryConfiguration.Commands.UpdateCountry;
public class UpdateCountryCommandHnadler : IRequestHandler<UpdateCountryCommand, CountryDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    /// <summary>
    /// UpdateCountryCommandHnadler
    /// </summary>
    /// <param name="context"></param>
    /// <param name="mapper"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public UpdateCountryCommandHnadler(IApplicationDbContext context, IMapper mapper)
    {
        this._context = context ?? throw new ArgumentNullException(nameof(context));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    Task<CountryDto> IRequestHandler<UpdateCountryCommand, CountryDto>.Handle(UpdateCountryCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
