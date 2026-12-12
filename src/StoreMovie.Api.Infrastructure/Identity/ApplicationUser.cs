using Microsoft.AspNetCore.Identity;
using StoreMovie.Api.Domain.Enums;

namespace StoreMovie.Api.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Solo las cuentas activas pueden iniciar sesión y usar la API.
    /// </summary>
    public AccountStatus Status { get; set; } = AccountStatus.Active;

    /// <summary>
    /// Motivo del último cambio a un estado no activo; null cuando la cuenta está activa.
    /// </summary>
    public AccountStatusReason? StatusReason { get; set; }

    public string? StatusNote { get; set; }

    public DateTime? StatusChangedAt { get; set; }

    /// <summary>
    /// Id del administrador que hizo el último cambio de estado.
    /// </summary>
    public string? StatusChangedBy { get; set; }
}
