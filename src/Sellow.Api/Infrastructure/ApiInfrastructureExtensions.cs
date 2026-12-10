using System.Diagnostics;
using Asp.Versioning;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Sellow.Modules.Users;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;

namespace Sellow.Api.Infrastructure;

internal static class ApiInfrastructureExtensions
{
    internal static WebApplicationBuilder AddApiInfrastructure(this WebApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
        builder.Services.AddSerilog((_, logger) =>
        {
            logger
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                .Enrich.FromLogContext();

            if (builder.Environment.IsDevelopment())
            {
                logger.WriteTo.Console(outputTemplate:
                    "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {TraceId}{NewLine}{Exception}");
            }
            else
            {
                logger.WriteTo.Console(new JsonFormatter(renderMessage: true));
            }
        });

        builder.Services.AddHealthChecks();

        builder.Services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Extensions["traceId"] = GetTraceId(context.HttpContext);
            };
        });

        builder.Services
            .AddApiVersioning(options => { options.ApiVersionReader = new UrlSegmentApiVersionReader(); })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi();

        builder.AddFirebaseAuthentication();

        return builder;
    }

    internal static WebApplication UseApiInfrastructure(this WebApplication app)
    {
        app.UseSerilogRequestLogging(options => options.EnrichDiagnosticContext =
            (diagnostics, context) => diagnostics.Set("TraceId", GetTraceId(context)));

        app.UseExceptionHandler();
        app.UseStatusCodePages();

        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    internal static void MapApiEndpoints(this WebApplication app)
    {
        var apiV1 = app.NewVersionedApi()
            .ReportApiVersions()
            .MapGroup("/api/v{version:apiVersion}")
            .HasApiVersion(1.0);

        apiV1.MapGet("/info", () => TypedResults.Ok(new { service = "Sellow.Api" }));

        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false
        });

        apiV1.MapUsersModule();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi().WithDocumentPerVersion();
            app.MapScalarApiReference(options => options.AddDocument("v1", "Sellow API v1"));

            apiV1
                .MapGet("/auth/check", TypedResults.NoContent)
                .RequireAuthorization();
        }
    }


    private static string GetTraceId(HttpContext context) =>
        Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
}
