namespace StoreMovie.Api.Application.Common.Interfaces;

using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Models;
using StoreMovie.Api.Domain.Common;
using StoreMovie.Api.Domain.Enums;

public interface IIdentityService
{
    Task<string> GetUserNameAsync(string userId);

    /// <summary>
    /// Nombres de usuario por Id de cuenta. Omite los Id que no existen.
    /// </summary>
    Task<IDictionary<string, string>> GetUserNamesAsync(IList<string> userIds, CancellationToken cancellationToken);

    /// <summary>
    /// Id de las cuentas cuyo correo o nombre de usuario contiene el texto. Es una consulta sin ejecutar, para
    /// usarla como subconsulta al filtrar datos de otras tablas por cuenta.
    /// </summary>
    IQueryable<string> SearchUserIds(string search);

    Task<bool> IsInRoleAsync(string userId, string role);

    Task<bool> AuthorizeAsync(string userId, string policyName);

    /// <summary>
    /// Crea una cuenta con el rol <see cref="Security.Roles.Consumer"/>.
    /// </summary>
    Task<(Result Result, string UserId)> CreateUserAsync(string userName, string password);

    Task<Result> DeleteUserAsync(string userId);

    /// <summary>
    /// Valida credenciales. Lanza <see cref="UnauthorizedAccessException"/> si no son válidas y
    /// <see cref="Exceptions.AccountInactiveException"/> si la cuenta no está activa.
    /// </summary>
    Task<UserResult> AuthenticateAsync(string email, string password);

    Task<PaginatedList<AccountDto>> GetAccountsAsync(
        string? search,
        AccountStatus? status,
        string? role,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken);

    Task<AccountDto?> GetAccountAsync(string userId, CancellationToken cancellationToken);

    Task<AccountDto> UpdateAccountStatusAsync(
        string userId,
        AccountStatus status,
        AccountStatusReason? reason,
        string? note,
        string changedBy,
        CancellationToken cancellationToken);

    /// <summary>
    /// Estado de la cuenta para validar cada petición autenticada (con caché corta).
    /// Devuelve null si la cuenta ya no existe.
    /// </summary>
    Task<AccountStatusInfo?> GetAccountStatusAsync(string userId, CancellationToken cancellationToken);
}
