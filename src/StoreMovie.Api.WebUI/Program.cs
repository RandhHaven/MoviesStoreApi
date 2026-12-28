using StoreMovie.Api.Domain.Entities.Commerce;
using StoreMovie.Api.Domain.Entities.Configuration;
using StoreMovie.Api.Infrastructure.Identity;
using StoreMovie.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace StoreMovie.Api.WebUI;

public class Program
{
    public async static Task Main(string[] args)
    {
        var host = CreateHostBuilder(args).Build();

        using (var scope = host.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();

                if (context.Database.IsSqlServer())
                {
                    context.Database.Migrate();
                }

                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var configuration = services.GetRequiredService<IConfiguration>();

                await ApplicationDbContextSeed.SeedDefaultUserAsync(
                    userManager,
                    roleManager,
                    configuration["Seed:Administrator:Email"],
                    configuration["Seed:Administrator:Password"]);

                await ApplicationDbContextSeed.AssignConsumerRoleToUsersWithoutRoleAsync(context, userManager);

                await ApplicationDbContextSeed.SeedPlansAsync(context, configuration.GetSection("Seed:Plans").Get<List<SubscriptionPlan>>());

                // MethodPayment.Code no tiene set público: sin esta opción el código quedaría vacío.
                await ApplicationDbContextSeed.SeedMethodPaymentsAsync(
                    context,
                    configuration.GetSection("Seed:MethodPayments").Get<List<MethodPayment>>(options => options.BindNonPublicProperties = true));
            }
            catch (Exception ex)
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

                logger.LogError(ex, "An error occurred while migrating or seeding the database.");

                throw;
            }
        }
        await host.RunAsync();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => 
                webBuilder.UseStartup<Startup>());
}