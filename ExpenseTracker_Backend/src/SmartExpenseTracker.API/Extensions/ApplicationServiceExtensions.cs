using AutoMapper;
using FluentValidation.AspNetCore;
using System.Reflection;

namespace SmartExpenseTracker.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        ILogger<IServiceCollection>? logger = null)
    {
        logger?.LogInformation("🔧 [Application] Starting service registration...");

        try
        {
            // AutoMapper configuration - scans Application assembly for profiles
            services.AddAutoMapper(cfg => cfg.AddMaps("SmartExpenseTracker.Application"));
            logger?.LogInformation("✅ [Application] AutoMapper configured");

            // FluentValidation — scans Application assembly for validators
            services.AddFluentValidationAutoValidation();
            logger?.LogInformation("✅ [Application] FluentValidation configured");

            logger?.LogInformation("✅ [Application] Service registration completed");
            return services;
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "❌ [Application] Error during service registration: {Message}", ex.Message);
            throw;
        }
    }
}