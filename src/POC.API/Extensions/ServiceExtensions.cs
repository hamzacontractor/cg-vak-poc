using Microsoft.Extensions.Options;
using POC.API.Configuration;

namespace POC.API.Extensions;

/// <summary>
/// Service extensions for API layer dependencies
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Registers API layer services including controllers, CORS, and Swagger
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="corsPolicyName">The name of the CORS policy</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddApiServices(this IServiceCollection services, string corsPolicyName)
    {
        // Add controllers
        services.AddControllers();

        services.ConfigureCors(corsPolicyName);

        // Add Swagger
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        // Add logging
        services.ConfigureLogging();

        return services;
    }

    private static IServiceCollection ConfigureCors(this IServiceCollection services, string corsPolicyName)
    {
        // Retrieve configured options
        var mvcClientOptions = services.BuildServiceProvider()
            .GetRequiredService<IOptions<MvcClientOptions>>()
            .Value
            ?? throw new InvalidOperationException("MvcClientOptions not configured");

        // Add CORS
        services.AddCors(options =>
        {
            options.AddPolicy(corsPolicyName, policy =>
            {
                policy.WithOrigins(mvcClientOptions.BaseUrl)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            });
        });

        return services;
    }

    private static IServiceCollection ConfigureLogging(this IServiceCollection services)
    {
        services.AddLogging(logging =>
        {
            logging.AddConsole();
            logging.AddDebug();
        });

        return services;
    }
}
