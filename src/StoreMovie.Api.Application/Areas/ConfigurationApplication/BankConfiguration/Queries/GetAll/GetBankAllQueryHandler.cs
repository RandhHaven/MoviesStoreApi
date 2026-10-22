using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.BankConfiguration.Queries.GetAll;

public sealed class GetBankAllQueryHandler : IRequestHandler<GetBankAllQuery, GenericObjectDto<BankDto>>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetBankAllQueryHandler(IApplicationDbContext _context, IMapper _mapper)
    {
        this.context = _context ?? throw new ArgumentNullException(nameof(_context));
        this.mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
    }

    public async Task<GenericObjectDto<BankDto>> Handle(GetBankAllQuery request, CancellationToken cancellationToken)
    {
        var listVm = new GenericObjectDto<BankDto>
        {
            List = await context.Banks
            .AsNoTracking()
            .ProjectTo<BankDto>(mapper.ConfigurationProvider)
            .OrderBy(t => t.Active)
            .ToListAsync(cancellationToken)
        };
        return listVm;
    }
}
