
using ClinicManagement.Contexts;
using ClinicManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var PendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(PendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {PendingMigrations.Count} pending migrations");
                await dbContext.Database.MigrateAsync();
            }
            var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
            await ClinicDataSeeder.SeedAsync(dbContext, filesPath, logger);
        }
    }
}
