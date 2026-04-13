using Microsoft.EntityFrameworkCore;
using SmartExpenseTracker.Infrastructure.Persistence;

namespace SmartExpenseTracker.API.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration,
        ILogger<IServiceCollection>? logger = null)
    {
        logger?.LogInformation("🔧 [Infrastructure] Starting service registration...");

        try
        {
            var provider = configuration["DatabaseProvider"] ?? "SqlServer";
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            logger?.LogInformation("🗄️ [Infrastructure] Database Provider: {Provider}", provider);
            logger?.LogInformation("📌 [Infrastructure] Connection String configured: {HasConnection}", 
                !string.IsNullOrEmpty(connectionString));

            services.AddDbContext<AppDbContext>(options =>
            {
                logger?.LogInformation("⚙️ [Infrastructure] Configuring DbContext with {Provider}...", provider);

                if (provider == "PostgreSQL")
                {
                    options.UseNpgsql(
                        connectionString ?? "",
                        x => x.CommandTimeout(10)); // 10 second timeout
                    logger?.LogInformation("✅ [Infrastructure] PostgreSQL configured with 10s timeout");
                }
                else if (provider == "InMemory")
                {
                    options.UseInMemoryDatabase("SmartExpenseTracker");
                    logger?.LogWarning("⚠️ [Infrastructure] Using IN-MEMORY database (Development Only)");
                }
                else // SQL Server default
                {
                    options.UseSqlServer(
                        connectionString ?? "",
                        x => x.CommandTimeout(10)); // 10 second timeout
                    logger?.LogInformation("✅ [Infrastructure] SQL Server configured with 10s timeout");
                }
            });

            logger?.LogInformation("✅ [Infrastructure] DbContext registration completed");
            return services;
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "❌ [Infrastructure] Error during service registration: {Message}", ex.Message);
            throw;
        }
    }
}
