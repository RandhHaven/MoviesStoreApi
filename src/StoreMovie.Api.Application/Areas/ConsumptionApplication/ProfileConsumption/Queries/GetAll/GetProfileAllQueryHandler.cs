using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Dto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConsumptionApplication.ProfileConsumption.Queries.GetAll;

public sealed class GetProfileAllQueryHandler : IRequestHandler<GetProfileAllQuery, GenericObjectDto<ProfileDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetProfileAllQueryHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<GenericObjectDto<ProfileDto>> Handle(GetProfileAllQuery request, CancellationToken cancellationToken)
    {
        var accountId = _currentUserService.UserId;

        return new GenericObjectDto<ProfileDto>
        {
            List = await _context.Profiles
                .AsNoTracking()
                .Where(p => p.AccountId == accountId)
                .OrderBy(p => p.DateCreated)
                .ThenBy(p => p.Name)
                .ProjectTo<ProfileDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }
}
