using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.ProvinceConfiguration.Queries.GetAll;

public sealed class GetProvinceAllQueryHandler : IRequestHandler<GetProvinceAllQuery, GetQueryDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetProvinceAllQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        this.context = _context ?? throw new ArgumentNullException(nameof(_context));
        this.mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<GetQueryDto> Handle(GetProvinceAllQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GetQueryDto
        {
            ListProvinces = await context.Provinces
            .AsNoTracking()
            .ProjectTo<ProvinceDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}