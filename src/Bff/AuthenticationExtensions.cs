using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

namespace Desic.Bff;

internal static class AuthenticationExtensions
{
    internal const string ConfigurationInvalidMessage = "Authentication is not configured: Authentication:Schemes:OpenIdConnect requires Authority (the identity provider), ClientId and ClientSecret";

    // users sign in at the identity provider; the tokens it issues are kept in an encrypted cookie that scripts in the browser can't read
    // the framework binds the settings from the configuration section Authentication:Schemes:OpenIdConnect, so changing providers is a configuration change
    internal static IServiceCollection AddBffAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "__Host-desic"; // this prefix makes browsers refuse the cookie unless it's secure and from exactly this host
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.ExpireTimeSpan = TimeSpan.FromHours(8); // without any activity; the identity provider can end the session earlier by no longer renewing the access token
                // the frontend decides when to sign in, so don't redirect its requests
                options.Events.OnRedirectToLogin = context => SetStatusCode(context.Response, StatusCodes.Status401Unauthorized);
                options.Events.OnRedirectToAccessDenied = context => SetStatusCode(context.Response, StatusCodes.Status403Forbidden);
                options.Events.OnValidatePrincipal = context => context.HttpContext.RequestServices.GetRequiredService<AccessTokenRenewal>().ValidateAsync(context);
            })
            .AddOpenIdConnect(options =>
            {
                options.MapInboundClaims = false; // keep the token's own claim names (e.g. "sub")
                options.ResponseType = OpenIdConnectResponseType.Code;
                options.SaveTokens = true;
                options.Events.OnRemoteFailure = context => // e.g. cancelled, or the sign in page was left open for too long
                {
                    context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(AuthenticationExtensions)).LogWarning(context.Failure, "Signing in failed");
                    context.Response.Redirect(Paths.SignInFailed);
                    context.HandleResponse();
                    return Task.CompletedTask;
                };
            });

        // fail at startup instead of when someone signs in
        services.AddOptions<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme)
            .PostConfigure(options =>
            {
                if (string.IsNullOrWhiteSpace(options.Authority) || string.IsNullOrWhiteSpace(options.ClientId) || string.IsNullOrWhiteSpace(options.ClientSecret)) throw new InvalidOperationException(ConfigurationInvalidMessage);
            })
            .ValidateOnStart();

        services.AddAuthorization();
        services.AddMemoryCache();
        services.AddSingleton<AccessTokenRenewal>();
        services.AddSingleton(TimeProvider.System);

        return services;
    }

    private static Task SetStatusCode(HttpResponse response, int statusCode)
    {
        response.StatusCode = statusCode;
        return Task.CompletedTask;
    }
}
