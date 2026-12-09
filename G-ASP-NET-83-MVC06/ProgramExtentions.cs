using G_ASP_NET_83_MVC05.DataSeeding;
using G_ASP_NET_83_MVC06.Contexts;
using Microsoft.EntityFrameworkCore;

namespace G_ASP_NET_83_MVC06
{
    public static class ProgramExtentions
    {
        public static async Task<WebApplication> MigrationAndSeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if ((await dbContext.Database.GetPendingMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, folderPath);

            return app;
        }
    }
}
