using Scalar.AspNetCore;
using VorshanPass.Api.Middleware.Documentation;
using VorshanPass.Api.Middleware.Observability;
using VorshanPass.Api.Middleware.Security;
using VorshanPass.Api.Middleware.ErrorHandling;
using VorshanPass.Api.Middleware.Auth;
using VorshanPass.Infrastructure;
using VorshanPass.Infrastructure.Data;
using VorshanPass.Infrastructure.Services;
using DotNetEnv;
using Microsoft.AspNetCore.HttpOverrides;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Versioning;
using MediatR;

namespace VorshanPass.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Env.TraversePath().Load();

            var builder = WebApplication.CreateBuilder(args);

            // ── Telemetry (Traces + Metrics + Logs → OpenObserve) ────────
            builder.AddOpenTelemetry("VorshanPassApi");

            // ── Controllers ──────────────────────────────────────────────
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });
            builder.Services.AddMemoryCache();
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            });

            // ── Database (from Infrastructure) ───────────────────────────
            builder.Services.AddInfrastructure(builder.Configuration);

            // ── MediatR ──────────────────────────────────────────────────
            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(VorshanPass.Application.Commands.Auth.RegisterUserCommand).Assembly);
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });

            // ── OpenAPI / Scalar ─────────────────────────────────────────
            builder.Services.AddOpenApiConfiguration();

            var app = builder.Build();

            // ── Forwarded Headers (for reverse proxy / Docker) ───────────
            var forwardedHeadersOptions = new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            };
            forwardedHeadersOptions.KnownIPNetworks.Clear();
            forwardedHeadersOptions.KnownProxies.Clear();
            app.UseForwardedHeaders(forwardedHeadersOptions);

            // ── Health & Docs ────────────────────────────────────────────
            app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).ExcludeFromDescription();
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.Title = "VorshanPass API";
                options.Theme = ScalarTheme.Alternate;
            });

            // ── CORS ─────────────────────────────────────────────────────
            var frontendUrl = builder.Configuration["FrontendUrl"] ?? "http://localhost:3000";
            app.UseCors(options =>
                options.WithOrigins(frontendUrl)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials()
            );

            // ── Middleware Pipeline ──────────────────────────────────────
            app.UseMiddleware<AuditMiddleware>();
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseMiddleware<RateLimitMiddleware>();
            app.UseMiddleware<CookieToBearerMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
