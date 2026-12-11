using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using StoreMovie.Api.Application.Common.Exceptions;
using StoreMovie.Api.Application.Common.Interfaces;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.GenreCatalog.Common;

/// <summary>
/// Regla de unicidad del nombre de un género, compartida por validadores y handlers:
/// se ignoran los espacios de los extremos y las mayúsculas, igual que el índice único con collation CI.
/// </summary>
public static class GenreNameRules
{
    public const int MaxNameLength = 100;
    public const string DuplicateNameMessage = "A genre with the same name already exists.";
    public const string NameTooLongMessage = "The genre name must be 100 characters or fewer.";

    /// <summary>
    /// Índice único sobre Genres.Name (GenreConfiguration). El motor lo nombra en el mensaje de la violación.
    /// </summary>
    public const string UniqueIndexName = "IX_Genres_Name";

    public static string Normalize(string name)
    {
        return name.Trim();
    }

    /// <summary>
    /// La longitud se mide sobre el nombre que se guarda, sin los espacios de los extremos.
    /// </summary>
    public static bool HasValidLength(string? name)
    {
        return name is null || Normalize(name).Length <= MaxNameLength;
    }

    /// <summary>
    /// Indica si otro género (distinto de <paramref name="excludedId"/>) ya usa ese nombre.
    /// LOWER del lado de SQL recorre la tabla, aceptable para el tamaño de Genres.
    /// </summary>
    public static async Task<bool> IsTakenAsync(IApplicationDbContext context, string? name, Guid? excludedId, CancellationToken cancellationToken)
    {
        // El nombre vacío lo reporta NotEmpty; sin esta guarda, un null lanzaría al normalizar (500 en vez de 400).
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        // Normalizado invariante en .NET para no depender de la cultura del servidor.
        var normalizedName = Normalize(name).ToLowerInvariant();

        return await context.Genres.AnyAsync(
            g => (excludedId == null || g.Id != excludedId) && g.Name.Trim().ToLower() == normalizedName,
            cancellationToken);
    }

    /// <summary>
    /// Guarda los cambios y, si el índice único de nombres rechaza el guardado porque otra petición
    /// creó el mismo nombre a la vez (entre la validación y el guardado), responde con el error de validación
    /// en lugar de un 500. Cualquier otro fallo se relanza tal cual.
    /// </summary>
    public static async Task SaveChangesAsync(IApplicationDbContext context, string name, Guid excludedId, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueNameViolation(ex))
        {
            // Sin el token del request: una cancelación aquí no debe reemplazar al error original.
            if (await IsTakenAsync(context, name, excludedId, CancellationToken.None))
            {
                throw new ValidationException(new[] { new ValidationFailure("Name", DuplicateNameMessage) }, ex);
            }

            throw;
        }
    }

    /// <summary>
    /// La violación de un índice no tiene tipo propio en EF Core, y Application no depende del proveedor:
    /// se reconoce por el nombre del índice en el mensaje de alguna excepción de la cadena.
    /// </summary>
    public static bool IsUniqueNameViolation(DbUpdateException exception)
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
