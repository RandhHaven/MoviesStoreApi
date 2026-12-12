namespace StoreMovie.Api.Application.Common.Security;

/// <summary>
/// Nombres de los roles de Identity usados en los atributos <see cref="AuthorizeAttribute"/>.
/// </summary>
public static class Roles
{
    public const string Administrator = "Administrator";

    /// <summary>
    /// Usuario final que consume el catálogo. Se asigna a toda cuenta creada por registro.
    /// </summary>
    public const string Consumer = "Consumer";
}
