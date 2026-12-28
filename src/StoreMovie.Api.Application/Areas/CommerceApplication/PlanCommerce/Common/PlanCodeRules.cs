using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CommerceApplication.PlanCommerce.Common;

/// <summary>
/// Regla de unicidad del código de un plan, compartida por validadores y handlers. El código se guarda en
/// mayúsculas y sin espacios en los extremos. Sigue el mismo criterio que <c>GenreNameRules</c>.
/// </summary>
public static class PlanCodeRules
{
    public const int MaxCodeLength = 20;
    public const string DuplicateCodeMessage = "A plan with the same code already exists.";
    public const string CodeTooLongMessage = "The plan code must be 20 characters or fewer.";

    /// <summary>
    /// Índice único sobre SubscriptionPlans.Code (SubscriptionPlanConfiguration). El motor lo nombra en el mensaje de la violación.
    /// </summary>
    public const string UniqueIndexName = "IX_SubscriptionPlans_Code";

    public static string Normalize(string code)
    {
        return code.Trim().ToUpperInvariant();
    }

    /// <summary>
    /// La longitud se mide sobre el código que se guarda, sin los espacios de los extremos.
    /// </summary>
    public static bool HasValidLength(string? code)
    {
        return code is null || Normalize(code).Length <= MaxCodeLength;
    }

    /// <summary>
    /// Indica si otro plan (distinto de <paramref name="excludedId"/>) ya usa ese código.
    /// </summary>
    public static async Task<bool> IsTakenAsync(IApplicationDbContext context, string? code, Guid? excludedId, CancellationToken cancellationToken)
    {
        // El código vacío lo reporta NotEmpty; sin esta guarda, un null lanzaría al normalizar (500 en vez de 400).
        if (string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        var normalizedCode = Normalize(code);

        return await context.SubscriptionPlans.AnyAsync(
            p => (excludedId == null || p.Id != excludedId) && p.Code == normalizedCode,
            cancellationToken);
    }

    /// <summary>
    /// Guarda los cambios y, si el índice único rechaza el guardado porque otra petición creó el mismo código
    /// a la vez (entre la validación y el guardado), responde con el error de validación en lugar de un 500.
    /// Cualquier otro fallo se relanza tal cual.
    /// </summary>
    public static async Task SaveChangesAsync(IApplicationDbContext context, string code, Guid excludedId, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueCodeViolation(ex))
        {
            // Sin el token del request: una cancelación aquí no debe reemplazar al error original.
            if (await IsTakenAsync(context, code, excludedId, CancellationToken.None))
            {
                throw new ValidationException(new[] { new ValidationFailure("Code", DuplicateCodeMessage) }, ex);
            }

            throw;
        }
    }

    /// <summary>
    /// La violación de un índice no tiene tipo propio en EF Core, y Application no depende del proveedor:
    /// se reconoce por el nombre del índice en el mensaje de alguna excepción de la cadena.
    /// </summary>
    public static bool IsUniqueCodeViolation(DbUpdateException exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current.Message.Contains(UniqueIndexName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
