using StoreMovie.Api.Application.Areas.CommerceApplication.Common;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.SubscriptionCommerce.Commands.CreateSubscription;

public sealed class CreateSubscriptionCommandValidator : PaymentCommandValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator(IApplicationDbContext context) : base(context)
    {
    }
}
