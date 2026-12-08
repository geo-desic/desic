using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Globalization;

namespace Desic.Bff;

// access tokens are only valid for a few minutes, so this replaces the one in the session cookie shortly before it expires
internal sealed class AccessTokenRenewal(IMemoryCache cache, ILogger<AccessTokenRenewal> logger, IOptionsMonitor<OpenIdConnectOptions> options, TimeProvider timeProvider)
{
    // the names used by the framework (SaveTokens)
    internal const string AccessTokenName = OpenIdConnectParameterNames.AccessToken;
    private const string ExpiresAtName = "expires_at";

    private static readonly TimeSpan _renewBeforeExpiration = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan _reuseResultFor = TimeSpan.FromMinutes(1);

    private readonly IMemoryCache _cache = cache;
    private readonly Lock _lock = new();
    private readonly ILogger<AccessTokenRenewal> _logger = logger;
    private readonly IOptionsMonitor<OpenIdConnectOptions> _options = options;
    private readonly TimeProvider _timeProvider = timeProvider;

    internal async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        if (!context.Request.Path.StartsWithSegments(Paths.Api)) return; // only the api needs the access token
        if (!DateTimeOffset.TryParse(context.Properties.GetTokenValue(ExpiresAtName), CultureInfo.InvariantCulture, out var expiresAt)) return; // unknown, the api rejects it once expired

        var now = _timeProvider.GetUtcNow();
        if (now < expiresAt - _renewBeforeExpiration) return;

        var refreshToken = context.Properties.GetTokenValue(OpenIdConnectParameterNames.RefreshToken);
        var result = string.IsNullOrEmpty(refreshToken) ? new Result(Status.Unavailable) : await RenewOnceAsync(refreshToken);
        if (result.Status == Status.Renewed)
        {
            foreach (var (name, value) in result.Tokens)
            {
                if (!string.IsNullOrEmpty(value)) context.Properties.UpdateTokenValue(name, value); // not every response has a new refresh or id token, the previous ones remain valid then
            }
            context.ShouldRenew = true; // send the updated cookie
        }
        else if (result.Status == Status.SessionEnded)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(context.Scheme.Name);
        }
        else if (now >= expiresAt)
        {
            context.RejectPrincipal(); // but keep the cookie, since the identity provider may only be unavailable for a moment
        }
    }

    // the browser sends several requests at once, and identity providers can end the session when a refresh token is used more than once
    private async Task<Result> RenewOnceAsync(string refreshToken)
    {
        var key = (typeof(AccessTokenRenewal), refreshToken);
        Task<Result>? task;
        lock (_lock)
        {
            if (!_cache.TryGetValue(key, out task) || task == null)
            {
                task = RenewAsync(refreshToken); // not cancelled with the request, since others may be waiting for it
                _cache.Set(key, task, _reuseResultFor);
            }
        }
        var result = await task;
        if (result.Status == Status.Unavailable) _cache.Remove(key); // try again with the next request
        return result;
    }

    private async Task<Result> RenewAsync(string refreshToken)
    {
        try
        {
            var oidcOptions = _options.Get(OpenIdConnectDefaults.AuthenticationScheme);
            var configuration = await oidcOptions.ConfigurationManager!.GetConfigurationAsync(CancellationToken.None);
            using var content = new FormUrlEncodedContent(new Dictionary<string, string?>
            {
                [OpenIdConnectParameterNames.ClientId] = oidcOptions.ClientId,
                [OpenIdConnectParameterNames.ClientSecret] = oidcOptions.ClientSecret,
                [OpenIdConnectParameterNames.GrantType] = OpenIdConnectGrantTypes.RefreshToken,
                [OpenIdConnectParameterNames.RefreshToken] = refreshToken,
            });
            using var response = await oidcOptions.Backchannel.PostAsync(configuration.TokenEndpoint, content);
            var message = new OpenIdConnectMessage(await response.Content.ReadAsStringAsync());
            if (response.IsSuccessStatusCode)
            {
                var expiresAt = _timeProvider.GetUtcNow().AddSeconds(int.Parse(message.ExpiresIn, CultureInfo.InvariantCulture));
                return new Result(Status.Renewed)
                {
                    Tokens = new()
                    {
                        [AccessTokenName] = message.AccessToken,
                        [ExpiresAtName] = expiresAt.ToString("o", CultureInfo.InvariantCulture),
                        [OpenIdConnectParameterNames.IdToken] = message.IdToken,
                        [OpenIdConnectParameterNames.RefreshToken] = message.RefreshToken,
                    },
                };
            }
            if (message.Error == "invalid_grant") // expired, signed out or disabled at the identity provider
            {
                _logger.LogInformation("The session has ended at the identity provider: {ErrorDescription}", message.ErrorDescription);
                return new Result(Status.SessionEnded);
            }
            _logger.LogError("The access token could not be renewed: {StatusCode} {Error} {ErrorDescription}", (int)response.StatusCode, message.Error, message.ErrorDescription);
        }
        catch (Exception ex) // the identity provider can't be reached or sent something unexpected
        {
            _logger.LogError(ex, "The access token could not be renewed");
        }
        return new Result(Status.Unavailable);
    }

    private enum Status
    {
        Renewed,
        SessionEnded,
        Unavailable,
    }

    private sealed record Result(Status Status)
    {
        public Dictionary<string, string?> Tokens { get; init; } = [];
    }
}
