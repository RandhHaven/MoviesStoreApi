namespace StoreMovie.Api.Infrastructure.Persistence;

using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

public static class ApplicationDbContextSeed
{
    /// <summary>
    /// Crea el rol de administrador y, si se configuraron credenciales, el usuario administrador.
    /// Sin email o contraseña solo se crea el rol: el usuario no se genera con valores por defecto.
    /// </summary>
    public static async Task SeedDefaultUserAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, string? email, string? password)
    {
        var administratorRole = new IdentityRole(Roles.Administrator);

        if (roleManager.Roles.All(r => r.Name != administratorRole.Name))
        {
            await roleManager.CreateAsync(administratorRole);
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (userManager.Users.All(u => u.UserName != email))
        {
            var administrator = new ApplicationUser { UserName = email, Email = email };

            var result = await userManager.CreateAsync(administrator, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"The administrator user could not be created: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }

            await userManager.AddToRolesAsync(administrator, new[] { Roles.Administrator });
        }
    }
}
