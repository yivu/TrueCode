using Microsoft.EntityFrameworkCore;
using TrueCode.MigrationService.Data;

namespace TrueCode.MigrationService;

internal sealed class MigrationWorker(IServiceProvider services, ILogger<MigrationWorker> logger, IHostApplicationLifetime lifetime)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Running database migrations...");

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MigrationDbContext>();
        await db.Database.MigrateAsync(stoppingToken);

        logger.LogInformation("Database migrations completed.");
        lifetime.StopApplication();
    }
}
