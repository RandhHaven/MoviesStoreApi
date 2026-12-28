using AutoMapper;
using MediatR;
using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CancelSubscription;

public sealed class CancelSubscriptionCommandHandler : IRequestHandler<CancelSubscriptionCommand, SubscriptionDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTime _dateTime;

    public CancelSubscriptionCommandHandler(IApplicationDbContext context, IMapper mapper, ICurrentUserService currentUserService, IDateTime dateTime)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _currentUserService = currentUserService ?? throw new ArgumentNullException(nameof(currentUserService));
        _dateTime = dateTime ?? throw new ArgumentNullException(nameof(dateTime));
    }

    public async Task<SubscriptionDto> Handle(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var now = _dateTime.Now;
        var subscription = await _context.GetOwnSubscriptionAsync(_currentUserService, cancellationToken);

        await _context.SaveSubscriptionChangeAsync(() =>
        {
            subscription.Status = SubscriptionStatus.Canceled;
            // Cancelar de nuevo conserva la fecha de la primera cancelación.
            subscription.CanceledAt ??= now;
        }, cancellationToken);

        return _mapper.Map<SubscriptionDto>(subscription).WithValidityOn(now);
    }
}
