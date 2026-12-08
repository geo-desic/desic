using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace Desic.Bff;

internal static class SecurityHeaders
{
    // the browser only loads scripts, styles, etc. from this address (so injected inline scripts don't run) and doesn't show the frontend inside of other sites
    // data: because vite includes small images in the code. there is no form-action because it would also block the redirect to the identity provider after the logout form
    internal const string ContentSecurityPolicy = "default-src 'self'; img-src 'self' data:; object-src 'none'; base-uri 'none'; frame-ancestors 'none'";

    // the vite dev server adds inline scripts and styles; everything else is the same, so that e.g. blocked external resources are noticed during development
    internal const string ContentSecurityPolicyDevServer = $"{ContentSecurityPolicy}; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'";

    // add this first, so that every response has the headers
    internal static void UseSecurityHeaders(this WebApplication app)
    {
        var contentSecurityPolicy = app.UsesFrontendDevServer() ? ContentSecurityPolicyDevServer : ContentSecurityPolicy;

        app.Use((context, next) =>
        {
            // set at the last moment, because error responses start by removing all headers and forwarded responses can contain the same ones
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.ContentSecurityPolicy = contentSecurityPolicy;
                context.Response.Headers[HeaderNames.XContentTypeOptions] = "nosniff";
                // the api's responses can contain personal data, so the browser doesn't keep them; an endpoint of the api can allow it with its own Cache-Control
                if (context.Request.Path.StartsWithSegments(Paths.Api) && StringValues.IsNullOrEmpty(context.Response.Headers.CacheControl)) context.Response.Headers.CacheControl = "no-store";
                return Task.CompletedTask;
            });
            return next(context);
        });

        if (!app.Environment.IsDevelopment()) app.UseHsts(); // the browser only uses https for this host from now on (30 days by default)
    }
}
