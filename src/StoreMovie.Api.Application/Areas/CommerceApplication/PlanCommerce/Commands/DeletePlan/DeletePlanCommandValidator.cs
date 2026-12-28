using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Commands.DeletePlan;

public sealed class DeletePlanCommandValidator : AbstractValidator<DeletePlanCommand>
{
    public const string InUseMessage = "The plan has subscriptions or payments. Deactivate it instead.";

    private readonly IApplicationDbContext _context;

    public DeletePlanCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Id)
            .MustAsync(NotBeInUse).WithMessage(InUseMessage);
    }

    /// <summary>
    /// También cuentan los pagos: el de un alta rechazada queda registrado sin suscripción (RN-18).
    /// </summary>
    private async Task<bool> NotBeInUse(Guid id, CancellationToken cancellationToken)
    {
        return !await _context.Subscriptions.AnyAsync(s => s.PlanId == id, cancellationToken)
            && !await _context.Payments.AnyAsync(p => p.PlanId == id, cancellationToken);
    }
}
