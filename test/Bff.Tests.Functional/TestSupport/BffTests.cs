using AwesomeAssertions;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Web;
using Yarp.ReverseProxy.Forwarder;

namespace Desic.Bff.Tests.Functional.TestSupport;

// runs the bff with its real authentication; only the identity provider, the api and the frontend's dev server are replaced
public abstract class BffTests : IDisposable
{
    protected const string ApiAddress = "https://api.test";
    protected const string FrontendAddress = "http://frontend.test";
    protected const string SessionCookieName = "__Host-desic";

    private readonly WebApplicationFactory<Program> _factory;

    protected BffTests(bool useFrontendFiles = false)
    {
        _factory = CreateFactory(useFrontendFiles);
        Client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://bff.test") }); // handles cookies like a browser
    }

    protected HttpClient Client { get; }
    protected FakeDestination Destination { get; } = new();
    protected FakeIdentityProvider IdentityProvider { get; } = new();

    protected static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
        GC.SuppressFinalize(this);
    }

    private WebApplicationFactory<Program> CreateFactory(bool useFrontendFiles) => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
    {
        builder.UseEnvironment("Test");
        builder.UseSetting("Api:Address", ApiAddress);
        builder.UseSetting("Frontend:Address", useFrontendFiles ? "" : FrontendAddress);
        if (useFrontendFiles) builder.UseSetting(WebHostDefaults.WebRootKey, Path.Combine(AppContext.BaseDirectory, "TestSupport", "wwwroot"));
        builder.UseSetting("Authentication:Schemes:OpenIdConnect:Authority", FakeIdentityProvider.Issuer);
        builder.UseSetting("Authentication:Schemes:OpenIdConnect:ClientId", FakeIdentityProvider.ClientId);
        builder.UseSetting("Authentication:Schemes:OpenIdConnect:ClientSecret", "test-secret");
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IForwarderHttpClientFactory>(Destination);
            services.Configure<OpenIdConnectOptions>(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                options.BackchannelHttpHandler = IdentityProvider;
                options.Configuration = IdentityProvider.Configuration;
            });
        });
    });

    // the complete login, returns the response that sends the browser back to the frontend
    protected async Task<HttpResponseMessage> SignIn(string loginPath = "/bff/login")
    {
        var challenge = await Client.GetAsync(loginPath, CancellationToken);
        challenge.StatusCode.Should().Be(HttpStatusCode.Redirect);
        challenge.Headers.Location!.GetLeftPart(UriPartial.Path).Should().Be(IdentityProvider.Configuration.AuthorizationEndpoint);
        var query = HttpUtility.ParseQueryString(challenge.Headers.Location.Query);
        query["code_challenge_method"].Should().Be("S256");
        IdentityProvider.Nonce = query["nonce"];

        // the identity provider's page submits this, so it is a cross-site request
        using var request = new HttpRequestMessage(HttpMethod.Post, "/signin-oidc") { Content = new FormUrlEncodedContent(new Dictionary<string, string> { ["code"] = "code", ["state"] = query["state"]! }) };
        request.Headers.Add("Sec-Fetch-Site", "cross-site");
        var response = await Client.SendAsync(request, CancellationToken);
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        return response;
    }

    protected Task<HttpResponseMessage> Send(HttpMethod method, string path, string? site = "same-origin")
    {
        var request = new HttpRequestMessage(method, path);
        if (site != null) request.Headers.Add("Sec-Fetch-Site", site);
        return Client.SendAsync(request, CancellationToken);
    }

    protected static string[] SetCookies(HttpResponseMessage response) => response.Headers.TryGetValues("Set-Cookie", out var values) ? [.. values] : [];
}
