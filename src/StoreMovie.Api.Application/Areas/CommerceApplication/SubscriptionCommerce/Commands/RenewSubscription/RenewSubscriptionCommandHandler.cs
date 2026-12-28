using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.RenewSubscription;

public sealed class RenewSubscriptionCommandHandler : IRequestHandler<RenewSubscriptionCommand, SubscriptionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;
    private readonly IPaymentGateway _paymentGateway;

    public RenewSubscriptionCommandHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService, IDateTime dateTime, IPaymentGateway paymentGateway)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTime = dateTime ?? throw new ArgumentNullException(nameof(dateTime));
        _paymentGateway = paymentGateway ?? throw new ArgumentNullException(nameof(paymentGateway));
    }

    public async Task<SubscriptionDto> Handle(RenewSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var now = _dateTime.Now;
        var subscription = await _context.GetOwnSubscriptionAsync(_currentUserService, cancellationToken);

        var quote = await _context.GetPaymentQuoteAsync(subscription.Plan, request, now, cancellationToken);
        var payment = await _context.ChargeAsync(
            _paymentGateway, quote, subscription.AccountId, subscription, NextPeriodStart(subscription, now), cancellationToken);

        // Sin el token del request: el cobro ya se hizo y tiene que quedar guardado.
        await _context.SaveSubscriptionChangeAsync(() =>
        {
            payment.SetPeriod(NextPeriodStart(subscription, now), quote.Plan);
            subscription.CurrentPeriodEnd = payment.PeriodEnd;
            subscription.Status = SubscriptionStatus.Active;
            subscription.CanceledAt = null;
        }, CancellationToken.None);

        return _mapper.Map<SubscriptionDto>(subscription).WithValidityOn(now);
    }

    /// <summary>
    /// Desde el fin vigente o, si ya venció, desde hoy (RN-19).
    /// </summary>
    private static DateTime NextPeriodStart(Subscription subscription, DateTime now)
    {
        return subscription.CurrentPeriodEnd.IsCurrentOn(now) ? subscription.CurrentPeriodEnd : now.Date;
    }
}
