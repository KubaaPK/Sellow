using System.Globalization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Sellow.Api.Infrastructure;

internal static class FirebaseAuthenticationExtensions
{
    internal static void AddFirebaseAuthentication(this WebApplicationBuilder builder)
    {
        var projectId = builder.Configuration["Firebase:ProjectId"]?.Trim();
        var issuer = string.IsNullOrEmpty(projectId)
            ? null
            : $"https://securetoken.google.com/{projectId}";

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = issuer;
                options.Audience = projectId;
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = false;
                options.SaveToken = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = issuer,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    RequireSignedTokens = true,
                    RequireExpirationTime = true,
                    ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                    TryAllIssuerSigningKeys = false,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = ValidateFirebaseClaims
                };
            });

        builder.Services.AddAuthorization();
    }

    private static Task ValidateFirebaseClaims(TokenValidatedContext context)
    {
        var principal = context.Principal;
        var subject = principal?.FindFirst("sub")?.Value;
        var latestAllowedTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                                + (long)context.Options.TokenValidationParameters.ClockSkew.TotalSeconds;

        if (principal is null ||
            string.IsNullOrWhiteSpace(subject) ||
            subject.Length > 128 ||
            !IsValidTimestamp(principal.FindFirst("iat")?.Value, latestAllowedTime) ||
            !IsValidTimestamp(principal.FindFirst("auth_time")?.Value, latestAllowedTime))
        {
            context.Fail("Invalid Firebase ID token claims.");
        }

        return Task.CompletedTask;
    }

    private static bool IsValidTimestamp(string? value, long latestAllowedTime) =>
        long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
        && seconds > 0
        && seconds <= latestAllowedTime;
}
