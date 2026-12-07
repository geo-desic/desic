namespace Desic.Bff;

// requests are authenticated by a cookie, which the browser also adds to requests started by other sites; SameSite=Strict prevents that,
// but not for other subdomains of the same domain. browsers always state where a request comes from in this header, and pages can't change it
internal static class CrossSiteRequestProtection
{
    internal static void UseCrossSiteRequestProtection(this WebApplication app)
        => app.Use(async (context, next) =>
        {
            var request = context.Request;
            var usesSession = request.Path.StartsWithSegments(Paths.Api) || request.Path.StartsWithSegments(Paths.Session);
            var canChangeSomething = !HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method) && !HttpMethods.IsOptions(request.Method);
            if (usesSession && canChangeSomething && request.Headers["Sec-Fetch-Site"] != "same-origin")
            {
                await Results.Problem(statusCode: StatusCodes.Status403Forbidden, detail: "This request must be sent by the frontend (Sec-Fetch-Site: same-origin)").ExecuteAsync(context);
                return;
            }
            await next(context);
        });
}
