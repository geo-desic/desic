using Microsoft.AspNetCore.Authentication;
using Microsoft.Net.Http.Headers;
using System.Net.Http.Headers;
using Yarp.ReverseProxy.Transforms;

namespace Desic.Bff;

internal static class Forwarding
{
    internal const string ConfigKeyApiAddress = "Api:Address";
    internal const string ConfigKeyFrontendAddress = "Frontend:Address";

    // sends requests of signed in users to the api, with their access token instead of the cookie
    internal static void MapApi(this WebApplication app)
    {
        var address = app.Configuration[ConfigKeyApiAddress];
        if (string.IsNullOrWhiteSpace(address)) throw new InvalidOperationException($"Required configuration value is null or empty: {ConfigKeyApiAddress}");

        app.MapForwarder($"{Paths.Api}/{{**path}}", address, context =>
        {
            context.AddPathRemovePrefix(Paths.Api);
            context.AddRequestHeaderRemove(HeaderNames.Cookie);
            context.AddRequestTransform(async transform =>
            {
                var accessToken = await transform.HttpContext.GetTokenAsync(AccessTokenRenewal.AccessTokenName);
                transform.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            });
            // the api's links are paths (e.g. /v1/users/{id}), which are below another path here
            context.AddResponseTransform(transform =>
            {
                var headers = transform.HttpContext.Response.Headers;
                if (headers.Location.ToString() is ['/', ..] location) headers.Location = Paths.Api + location;
                return ValueTask.CompletedTask;
            });
        }).RequireAuthorization();
    }

    // during development the frontend comes from the vite dev server, so the browser only uses a single address (as when deployed)
    internal static void MapFrontend(this WebApplication app)
    {
        var address = app.Configuration[ConfigKeyFrontendAddress];
        if (string.IsNullOrWhiteSpace(address)) return;

        app.MapForwarder("/{**path}", address, context => context.AddRequestHeaderRemove(HeaderNames.Cookie));
    }
}
