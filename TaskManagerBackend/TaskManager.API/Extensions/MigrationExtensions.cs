using Microsoft.EntityFrameworkCore;
using TaskManager.Infrastructure.Data;

namespace TaskManager.API.Extensions;

public static class MigrationExtensions
{
    /**
     * Extracts pending migrations and applies them automatically on application startup
     * introducing an automated structural retry logic behavior for container environments.
     */
    public static void ApplyPendingMigrations(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Enforces structural retry loop limits
        const int maxRetryAttempts = 4;
        const int delayBetweenRetriesSeconds = 5;

        for (int i = 0; i < maxRetryAttempts; i++)
        {
            try
            {
                // Fires the physical database migration and seeding engine scripts
                dbContext.Database.Migrate();
                break;
            }
            catch (Exception)
            {
                if (i == maxRetryAttempts - 1)
                {
                    // Bubbles up the exception if all attempts are completely exhausted
                    throw;
                }

                // Pauses thread execution before launching the next retry loop vector
                Thread.Sleep(TimeSpan.FromSeconds(delayBetweenRetriesSeconds));
            }
        }
    }
}
