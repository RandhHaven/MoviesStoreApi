using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetMyPaymentsPagination;

public sealed class GetMyPaymentWithPaginationHandler : IRequestHandler<GetMyPaymentWithPagination, PaginatedList<PaymentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetMyPaymentWithPaginationHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
    }

    public async Task<PaginatedList<PaymentDto>> Handle(GetMyPaymentWithPagination request, CancellationToken cancellationToken)
    {
        var accountId = _currentUserService.UserId;

        return await _context.Payments
            .AsNoTracking()
            .Where(p => p.AccountId == accountId)
            .OrderByDescending(p => p.DateCreated)
            .ThenBy(p => p.Id)
            .ProjectTo<PaymentDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
