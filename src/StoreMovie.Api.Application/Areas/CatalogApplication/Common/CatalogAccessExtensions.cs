using StoreMovie.Api.Application.Common.Interfaces;
using StoreMovie.Api.Application.Common.Security;

namespace StoreMovie.Api.Application.Areas.CatalogApplication.Common;

public static class CatalogAccessExtensions
{
    /// <summary>
    /// Indica si el usuario actual administra el catálogo. Los que no, solo ven contenido publicado.
    /// </summary>
    public static async Task<bool> IsCatalogAdministratorAsync(this IIdentityService identityService, ICurrentUserService currentUserService)
    {
        return currentUserService.UserId is not null
            && await identityService.IsInRoleAsync(currentUserService.UserId, Roles.Administrator);
    }
}
