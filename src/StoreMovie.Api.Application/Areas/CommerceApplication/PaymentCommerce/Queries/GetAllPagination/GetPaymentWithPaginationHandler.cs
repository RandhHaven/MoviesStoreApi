using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Mappings;
using StoreMovie.Api.Application.Common.Models;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PaymentCommerce.Queries.GetAllPagination;

public sealed class GetPaymentWithPaginationHandler : IRequestHandler<GetPaymentWithPagination, PaginatedList<PaymentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetPaymentWithPaginationHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public async Task<PaginatedList<PaymentDto>> Handle(GetPaymentWithPagination request, CancellationToken cancellationToken)
    {
        var query = _context.Payments.AsNoTracking();

        if (request.Status.HasValue)
        {
            query = query.Where(p => p.Status == request.Status.Value);
        }

        if (request.From.HasValue)
        {
            var from = request.From.Value.Date;
            query = query.Where(p => p.DateCreated >= from);
        }

        if (request.To.HasValue)
        {
            var nextDay = request.To.Value.Date.AddDays(1);
            query = query.Where(p => p.DateCreated < nextDay);
        }

        if (!string.IsNullOrWhiteSpace(request.AccountId))
        {
            query = query.Where(p => p.AccountId == request.AccountId);
        }

        return await query
            .OrderByDescending(p => p.DateCreated)
            .ThenBy(p => p.Id)
            .ProjectTo<PaymentDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}
