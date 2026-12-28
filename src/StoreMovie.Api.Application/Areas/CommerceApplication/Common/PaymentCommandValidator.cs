using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.Common;

/// <summary>
/// Reglas compartidas por los validadores de la cotización, el alta y la renovación. Si las cuotas están
/// permitidas depende de la promoción aplicada: lo resuelve <see cref="PaymentQuoteCalculator"/>.
/// </summary>
public abstract class PaymentCommandValidator<T> : AbstractValidator<T> where T : IPaymentCommand
{
    public const string PaymentMethodMessage = "The payment method does not exist.";
    public const string BankMessage = "The bank does not exist or is not active.";

    private readonly IApplicationDbContext _context;

    protected PaymentCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.PaymentMethod).NotEmpty();
        RuleFor(v => v.PaymentMethod)
            .MustAsync(PaymentMethodExists).WithMessage(PaymentMethodMessage)
            .When(v => !string.IsNullOrWhiteSpace(v.PaymentMethod));

        RuleFor(v => v.Bank)
            .MustAsync(BankIsActive).WithMessage(BankMessage)
            .When(v => !string.IsNullOrWhiteSpace(v.Bank));

        RuleFor(v => v.Dues).GreaterThanOrEqualTo(1);
    }

    private async Task<bool> PaymentMethodExists(string paymentMethod, CancellationToken cancellationToken)
    {
        var code = paymentMethod.Trim();
        return await _context.MethodPayments.AnyAsync(m => m.Code == code, cancellationToken);
    }

    private async Task<bool> BankIsActive(string? bank, CancellationToken cancellationToken)
    {
        var code = bank!.Trim();
        return await _context.Banks.AnyAsync(b => b.Code == code && b.Active, cancellationToken);
    }
}
