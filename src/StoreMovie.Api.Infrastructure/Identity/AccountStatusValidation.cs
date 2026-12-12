namespace StoreMovie.Api.Infrastructure.Identity;

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using StoreMovie.Api.Application.Areas.UserApplication.Dto;
using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Domain.Enums;

/// <summary>
/// Rechaza los JWT de cuentas que dejaron de estar activas, sin esperar a que el token caduque.
/// </summary>
public static class AccountStatusValidation
{
    /// <summary>
    /// Clave de HttpContext.Items donde queda el estado de la cuenta rechazada, para incluirlo en la respuesta 401.
    /// </summary>
    public const string InactiveAccountItemKey = "MoviesStore.InactiveAccount";

    public static async Task OnTokenValidated(TokenValidatedContext context)
    {
        var userId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            context.Fail("The token does not identify a user.");
            return;
        }

        var identityService = context.HttpContext.RequestServices.GetRequiredService<IIdentityService>();
        var account = await identityService.GetAccountStatusAsync(userId, context.HttpContext.RequestAborted);

        if (account is { IsActive: true })
        {
            return;
        }

        // Una cuenta eliminada se trata como inhabilitada.
        context.HttpContext.Items[InactiveAccountItemKey] = account ?? new AccountStatusInfo(AccountStatus.Disabled, null);
        context.Fail("The account is not active.");
    }
}
