namespace StoreMovie.Api.Infrastructure.Persistence;

using StoreMovie.Api.Application.Common.Security;
using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class ApplicationDbContextSeed
{
    private static readonly string[] DefaultRoles = { Roles.Administrator, Roles.Consumer };

    /// <summary>
    /// Crea los roles de administrador y consumidor y, si se configuraron credenciales, el usuario administrador.
    /// Sin email o contraseña solo se crean los roles: el usuario no se genera con valores por defecto.
    /// </summary>
    public static async Task SeedDefaultUserAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, string? email, string? password)
    {
        foreach (var roleName in DefaultRoles)
        {
            if (roleManager.Roles.All(r => r.Name != roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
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

    /// <summary>
    /// Crea los planes configurados si todavía no hay ninguno. Con al menos un plan no hace nada, para no volver
    /// a crear los que un administrador haya borrado o cambiado de código.
    /// </summary>
    public static async Task SeedPlansAsync(ApplicationDbContext context, IEnumerable<SubscriptionPlan>? plans)
    {
        if (plans is null || await context.SubscriptionPlans.AnyAsync())
        {
            return;
        }

        context.SubscriptionPlans.AddRange(plans);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Crea los medios de pago configurados si todavía no hay ninguno, con el mismo criterio que los planes.
    /// </summary>
    public static async Task SeedMethodPaymentsAsync(ApplicationDbContext context, IEnumerable<MethodPayment>? methodPayments)
    {
        if (methodPayments is null || await context.MethodPayments.AnyAsync())
        {
            return;
        }

        context.MethodPayments.AddRange(methodPayments);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Las cuentas creadas antes de existir el rol de consumidor no tienen rol: se les asigna Consumer.
    /// Después de la primera ejecución no encuentra cuentas y no hace nada.
    /// </summary>
    public static async Task AssignConsumerRoleToUsersWithoutRoleAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        var usersWithoutRole = await context.Users
            .Where(u => !context.UserRoles.Any(ur => ur.UserId == u.Id))
            .ToListAsync();

        foreach (var user in usersWithoutRole)
        {
            var result = await userManager.AddToRoleAsync(user, Roles.Consumer);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"The consumer role could not be assigned to {user.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }
}
