using Microsoft.Extensions.DependencyInjection;
using POC.Domain.Services;

namespace POC.Domain.Extensions;

/// <summary>
/// Service extensions for Domain layer dependencies
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Registers Domain layer services including validators and domain services
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        // Add Domain services
        services.AddScoped<ITextValidator, TextValidator>();

        return services;
    }
}
