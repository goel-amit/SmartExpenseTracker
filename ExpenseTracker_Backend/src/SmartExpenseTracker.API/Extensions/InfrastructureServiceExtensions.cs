using Microsoft.EntityFrameworkCore;
using SmartExpenseTracker.Infrastructure.Persistence;

namespace SmartExpenseTracker.API.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["DatabaseProvider"];
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
        {
            if (provider == "PostgreSQL")
                options.UseNpgsql(connectionString);
            else
                options.UseSqlServer(connectionString);
        });

        return services;
    }
}
