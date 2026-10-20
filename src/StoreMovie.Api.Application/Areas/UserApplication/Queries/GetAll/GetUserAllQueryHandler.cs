using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.EntitiesDto.UsersDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.UserApplication.Queries.GetAll;
public class GetUserAllQueryHandler : IRequestHandler<GetUserAllQuery, GenericObjectDto<UserDto>>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetUserAllQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<GenericObjectDto<UserDto>> Handle(GetUserAllQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GenericObjectDto<UserDto>
        {
            List = await context.DbUsers
            .AsNoTracking()
            .ProjectTo<UserDto>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}
