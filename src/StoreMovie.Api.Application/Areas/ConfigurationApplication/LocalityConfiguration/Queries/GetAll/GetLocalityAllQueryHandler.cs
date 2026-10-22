using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.LocalityConfiguration.Queries.GetAll;


internal sealed class GetLocalityAllQueryHandler : IRequestHandler<GetLocalityAllQuery, GenericObjectDto<LocalityDto>>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetLocalityAllQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<GenericObjectDto<LocalityDto>> Handle(GetLocalityAllQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GenericObjectDto<LocalityDto>
        {
            List = await context.Localities
            .AsNoTracking()
            .ProjectTo<LocalityDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}