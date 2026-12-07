using Microsoft.Net.Http.Headers;
using Yarp.ReverseProxy.Transforms;

namespace Desic.Bff;

// during development the frontend comes from the vite dev server (when its address is set), otherwise from the built files in wwwroot
internal static class Frontend
{
    internal const string ConfigKeyAddress = "Frontend:Address";

    private static readonly StaticFileOptions _fileOptions = new() { OnPrepareResponse = context => SetCacheControl(context.Context) };

    internal static bool UsesFrontendDevServer(this WebApplication app) => GetDevServerAddress(app) != null;

    // the files are public, so add this before authentication
    internal static void UseFrontendFiles(this WebApplication app)
    {
        if (!app.UsesFrontendDevServer()) app.UseStaticFiles(_fileOptions);
    }

    internal static void MapFrontend(this WebApplication app)
    {
        if (GetDevServerAddress(app) is { } address)
        {
            app.MapForwarder("/{**path}", address, context => context.AddRequestHeaderRemove(HeaderNames.Cookie));
        }
        else
        {
            app.MapFallbackToFile("index.html", _fileOptions); // any path without a file extension, so the frontend can have its own paths
        }
    }

    private static string? GetDevServerAddress(WebApplication app) => app.Configuration[ConfigKeyAddress] is { } address && !string.IsNullOrWhiteSpace(address) ? address : null;

    // vite puts a hash of the content in the file names in assets, so these never change; the browser has to check the others (e.g. index.html) for a new version
    private static void SetCacheControl(HttpContext context)
        => context.Response.Headers.CacheControl = context.Request.Path.StartsWithSegments("/assets") ? "public, max-age=31536000, immutable" : "no-cache";
}
