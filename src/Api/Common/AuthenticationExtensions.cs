using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace Desic.Api.Common;

internal static class AuthenticationExtensions
{
    internal const string ConfigurationInvalidMessage = "Authentication is not configured: Authentication:Schemes:Bearer requires at least one audience (ValidAudience or ValidAudiences) and either Authority (the identity provider) or an issuer (ValidIssuer or ValidIssuers)";

    // access tokens (jwt) are issued by an external identity provider and only validated here
    // the framework binds the settings from the configuration section Authentication:Schemes:Bearer, so changing providers is a configuration change
    internal static IServiceCollection AddApiAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // keep the token's own claim names (e.g. "sub")
                // the framework's configuration binding turns these off when no issuer/audience is listed, which would accept tokens meant for other apps or tenants
                options.TokenValidationParameters.ValidateAudience = true;
                options.TokenValidationParameters.ValidateIssuer = true;
            });

        // fail at startup instead of rejecting every request
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Validate(HasAudienceAndIssuer, ConfigurationInvalidMessage)
            .ValidateOnStart();

        services.AddOptions<ExternalIdentityOptions>().BindConfiguration(ExternalIdentityOptions.SectionName);
        services.AddSingleton<IExternalIdentityReader, ExternalIdentityReader>();

        // everything requires a valid token unless it explicitly allows anonymous access
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    private static bool HasAudienceAndIssuer(JwtBearerOptions options)
    {
        var parameters = options.TokenValidationParameters;
        return HasValue(parameters.ValidAudience, parameters.ValidAudiences)
            && (!string.IsNullOrWhiteSpace(options.Authority) || HasValue(parameters.ValidIssuer, parameters.ValidIssuers));
    }

    private static bool HasValue(string? value, IEnumerable<string>? values)
        => !string.IsNullOrWhiteSpace(value) || values?.Any(x => !string.IsNullOrWhiteSpace(x)) == true;
}
