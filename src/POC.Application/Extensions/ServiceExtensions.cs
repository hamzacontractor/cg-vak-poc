using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using POC.Application.Behaviors;
using POC.Application.Commands.EchoText;

namespace POC.Application.Extensions;

/// <summary>
/// Service extensions for Application layer dependencies
/// </summary>
public static class ServiceExtensions
{
    /// <summary>
    /// Registers Application layer services including MediatR, FluentValidation, and pipeline behaviors
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Add MediatR
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssemblyContaining<EchoTextHandler>());

        // Add FluentValidation
        services.AddValidatorsFromAssemblyContaining<EchoTextValidator>();

        // Add validation pipeline behavior
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
