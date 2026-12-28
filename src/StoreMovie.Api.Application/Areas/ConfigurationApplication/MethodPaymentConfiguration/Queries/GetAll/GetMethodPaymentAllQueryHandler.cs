using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.EntitiesDto.ConfigurationDto;
using StoreMovie.Api.Application.Common.EntitiesDto.GenericDto;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.ConfigurationApplication.MethodPaymentConfiguration.Queries.GetAll;

public sealed class GetMethodPaymentAllQueryHandler : IRequestHandler<GetMethodPaymentAllQuery, GenericObjectDto<MethodPaymentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMethodPaymentAllQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<GenericObjectDto<MethodPaymentDto>> Handle(GetMethodPaymentAllQuery request, CancellationToken cancellationToken)
    {
        return new GenericObjectDto<MethodPaymentDto>
        {
            List = await _context.MethodPayments
                .AsNoTracking()
                .OrderBy(m => m.Description)
                .ProjectTo<MethodPaymentDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }
}
