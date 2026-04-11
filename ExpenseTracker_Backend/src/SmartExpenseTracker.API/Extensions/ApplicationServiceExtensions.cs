using FluentValidation.AspNetCore;

namespace SmartExpenseTracker.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // AutoMapper will be added in Step 4 when entities and DTOs are defined
        // FluentValidation — scans Application assembly for validators
        services.AddFluentValidationAutoValidation();

        return services;
    }
}