using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.RenewSubscription;

public sealed class RenewSubscriptionCommandValidator : PaymentCommandValidator<RenewSubscriptionCommand>
{
    public RenewSubscriptionCommandValidator(IApplicationDbContext context) : base(context)
    {
    }
}
