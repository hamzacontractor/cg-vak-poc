using POC.API.Configuration;
using POC.API.Extensions;
using POC.API.Middleware;
using POC.Application.Extensions;
using POC.Domain.Extensions;

namespace POC.API;

public static class Startup
{
    public const string corsPolicyName = "MvcClient";

    /// <summary>
    /// Configures services for the application
    /// </summary>
    /// <param name="builder"></param>
    public static WebApplicationBuilder ConfigureServices(this WebApplicationBuilder builder)
    {
        // Configure options
        builder.ConfigureOptions();

        // Add services to the container
        builder.Services.AddApiServices(corsPolicyName);
        builder.Services.AddApplicationServices();
        builder.Services.AddDomainServices();

        return builder;
    }

    /// <summary>
    /// Configures the HTTP request pipeline
    /// </summary>
    /// <param name="app"></param>
    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseCors(corsPolicyName);

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.MapControllers();

        return app;
    }

    private static void ConfigureOptions(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<MvcClientOptions>(options =>
        {
            options.BaseUrl = builder.Configuration.GetSection(MvcClientOptions.SectionName).GetValue<string>("BaseUrl") ?? string.Empty;
        });
    }
}