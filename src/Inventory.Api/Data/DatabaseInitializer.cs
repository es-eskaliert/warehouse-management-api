using Microsoft.EntityFrameworkCore;

namespace Inventory.Api.Data;

/// <summary>Створює схему БД під час старту, з повторними спробами, поки PostgreSQL піднімається.</summary>
public static class DatabaseInitializer
{
    public static async Task EnsureCreatedAsync(IServiceProvider services, ILogger logger, int attempts = 10)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                using var scope = services.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
                var created = await db.Database.EnsureCreatedAsync();
                logger.LogInformation(created
                    ? "Схему бази даних створено."
                    : "Схема бази даних уже існує, дані збережено.");
                return;
            }
            catch (Exception ex) when (attempt < attempts)
            {
                logger.LogWarning("PostgreSQL ще недоступний (спроба {Attempt}/{Total}): {Message}", attempt, attempts, ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }
}
