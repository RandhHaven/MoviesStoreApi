using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.ApplicationConfiguration.CountryConfiguration.Queries.GetAll;
internal sealed class GetCountryAllQueryHandler : IRequestHandler<GetCountryAllQuery, GenericObjectDto<CountryDto>>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetCountryAllQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        this.context = _context ?? throw new ArgumentNullException(nameof(_context));
        this.mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<GenericObjectDto<CountryDto>> Handle(GetCountryAllQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GenericObjectDto<CountryDto>
        {
            List = await context.Countries
            .AsNoTracking()
            .ProjectTo<CountryDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}