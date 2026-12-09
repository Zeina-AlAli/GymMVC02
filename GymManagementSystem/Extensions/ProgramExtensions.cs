using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Extensions
{
    public static class ProgramExtensions
    {
        public async static Task MigtrateAnsSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope(); //Explicit Injection of Services
            var dbContext = scope.ServiceProvider.GetRequiredService<GymContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            //Check if there any pending migrations and apply them
            var pending = await dbContext.Database.GetPendingMigrationsAsync();
            if (pending.Count() > 0)
            {
                logger.LogInformation("Applying pending migrations...");
                await dbContext.Database.MigrateAsync();
                logger.LogInformation("Migrations applied successfully.");

            }
            var folderSeedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

            await GymDataSeeding.SeedAsync(dbContext, folderSeedPath, logger);
        }

    }
}
