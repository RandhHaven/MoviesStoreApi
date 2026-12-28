using AutoMapper;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Entities.Commerce;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CreateSubscription;

public sealed class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, SubscriptionDto>
{
    public const string AlreadySubscribedMessage = "The account already has a current subscription.";

    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;
    private readonly IPaymentGateway _paymentGateway;

    public CreateSubscriptionCommandHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService, IDateTime dateTime, IPaymentGateway paymentGateway)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTime = dateTime ?? throw new ArgumentNullException(nameof(dateTime));
        _paymentGateway = paymentGateway ?? throw new ArgumentNullException(nameof(paymentGateway));
    }

    public async Task<SubscriptionDto> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var accountId = _currentUserService.UserId!;
        var now = _dateTime.Now;

        var plan = await _context.SubscriptionPlans.SingleOrDefaultAsync(p => p.Id == request.PlanId, cancellationToken)
            ?? throw new NotFoundException(nameof(SubscriptionPlan), request.PlanId);

        if (await HasCurrentSubscriptionAsync(accountId, now, cancellationToken))
        {
            throw AlreadySubscribed();
        }

        var quote = await _context.GetPaymentQuoteAsync(plan, request, now, cancellationToken);
        var payment = await _context.ChargeAsync(_paymentGateway, quote, accountId, subscription: null, now.Date, cancellationToken);

        var subscription = new Subscription
        {
            AccountId = accountId,
            Plan = plan,
            StartDate = payment.PeriodStart,
            CurrentPeriodEnd = payment.PeriodEnd
        };
        payment.Subscription = subscription;
        _context.Subscriptions.Add(subscription);

        // Desde aquí, sin el token del request: el cobro ya se hizo y tiene que quedar guardado.
        try
        {
            await _context.SaveChangesAsync(CancellationToken.None);
        }
        catch (DbUpdateException)
        {
            // Otra alta simultánea de la misma cuenta ganó (índice único por cuenta y fecha de inicio):
            // el pago aprobado se conserva sin suscripción, para poder reclamarlo.
            payment.Subscription = null;
            payment.SubscriptionId = null;
            _context.Subscriptions.Remove(subscription);

            if (!await HasCurrentSubscriptionAsync(accountId, now, CancellationToken.None))
            {
                throw;
            }

            await _context.SaveChangesAsync(CancellationToken.None);
            throw AlreadySubscribed();
        }

        return _mapper.Map<SubscriptionDto>(subscription).WithValidityOn(now);
    }

    private async Task<bool> HasCurrentSubscriptionAsync(string accountId, DateTime date, CancellationToken cancellationToken)
    {
        return await _context.Subscriptions.CurrentOn(date).AnyAsync(s => s.AccountId == accountId, cancellationToken);
    }

    private static ValidationException AlreadySubscribed()
    {
        return new ValidationException(new[] { new ValidationFailure(nameof(CreateSubscriptionCommand.PlanId), AlreadySubscribedMessage) });
    }
}
