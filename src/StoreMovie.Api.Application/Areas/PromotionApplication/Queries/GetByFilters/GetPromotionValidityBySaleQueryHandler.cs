namespace StoreMovie.Api.Application.Areas.PromotionApplication.Queries.GetByFilters;

using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.PromotionApplication.Common;
using StoreMovie.Api.Application.Common.EntitiesDto;
using StoreMovie.Api.Application.Common.EntitiesDto.PromotionsDto;
using StoreMovie.Api.Application.Common.Interfaces;

internal sealed class GetPromotionValidityBySaleQueryHandler : IRequestHandler<GetPromotionValidityBySaleQuery, GetQueryPromotionSaleDto>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;
    private readonly IDateTime dateTime;

    public GetPromotionValidityBySaleQueryHandler(IApplicationDbContext _context, IMapper _mapper, IDateTime _dateTime)
    {
        context = _context ?? throw new ArgumentNullException(nameof(_context));
        mapper = _mapper ?? throw new ArgumentNullException(nameof(_mapper));
        dateTime = _dateTime ?? throw new ArgumentNullException(nameof(_dateTime));
    }

    public async Task<GetQueryPromotionSaleDto> Handle(GetPromotionValidityBySaleQuery request, CancellationToken cancellationToken)
    {
        var paymentMethods = SplitCodes(request.PaymentMethods);
        var banks = SplitCodes(request.Banks);
        var categories = request.CategoriesProducts
            .SelectMany(c => SplitCodes(c))
            .Select(c => int.TryParse(c, out var code) ? code : (int?)null)
            .Where(c => c.HasValue)
            .Select(c => c!.Value)
            .ToList();

        var query = context.PromotionConfigures
            .AsNoTracking()
            .ValidOn(request.Date ?? dateTime.Now);

        if (paymentMethods.Any())
        {
            query = query.Where(pc => pc.MeansPaymentId == null || paymentMethods.Contains(pc.MeansPayment!.Code));
        }

        if (banks.Any())
        {
            query = query.Where(pc => pc.BankId == null || banks.Contains(pc.Bank!.Code));
        }

        if (categories.Any())
        {
            query = query.Where(pc => pc.ProductCategoryId == null || categories.Contains(pc.ProductCategory!.Code));
        }

        return new GetQueryPromotionSaleDto
        {
            ListPromotionsSale = await query
                .OrderByDescending(pc => pc.PorcentajeDeDescuento)
                .ThenBy(pc => pc.Promotion.Code)
                .ProjectTo<PromotionSaleDto>(mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken)
        };
    }

    private static List<string> SplitCodes(string? codes)
    {
        return (codes ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct()
            .ToList();
    }
}
