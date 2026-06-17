using CycleCare.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CycleCare.Infrastructure.Persistence;

public static class DbInitializer
{
    /// <summary>
    /// Brings the database schema up to date and optionally seeds demo data.
    /// Uses EF migrations when present; otherwise falls back to EnsureCreated so a
    /// fresh checkout runs end-to-end without a generated migration.
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider services, bool seed, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<AppDbContext>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        if (db.Database.GetMigrations().Any())
        {
            logger.LogInformation("Applying EF Core migrations...");
            await db.Database.MigrateAsync(ct);
        }
        else
        {
            logger.LogWarning("No EF migrations found; using EnsureCreated(). Generate migrations for production.");
            await db.Database.EnsureCreatedAsync(ct);
        }

        if (seed)
        {
            var hasher = sp.GetRequiredService<IPasswordHasher>();
            await DataSeeder.SeedAsync(db, hasher, ct);
            logger.LogInformation("Demo seed data ensured.");
        }
    }
}
