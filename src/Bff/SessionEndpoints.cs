using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Desic.Bff;

// the browser has to navigate to these (a link for login, a form for logout) since both continue at the identity provider
internal static class SessionEndpoints
{
    internal static void MapSessionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup(Paths.Session);

        group.MapGet("/login", (string? returnUrl) =>
        {
            var redirectUri = RedirectHttpResult.IsLocalUrl(returnUrl) ? returnUrl : "/"; // never send anyone to another site
            return Results.Challenge(new AuthenticationProperties { RedirectUri = redirectUri }, [OpenIdConnectDefaults.AuthenticationScheme]);
        });

        group.MapPost("/logout", async (HttpContext context) =>
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                return Results.SignOut(new AuthenticationProperties { RedirectUri = "/" }, [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]);
            }
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); // the session may have ended already, still remove its cookie
            return Results.LocalRedirect("/");
        });
    }
}
