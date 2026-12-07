using AwesomeAssertions;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;

namespace Desic.Bff.Tests.Functional.TestSupport;

// stands in for the token endpoint of the external identity provider
public sealed class FakeIdentityProvider : HttpMessageHandler
{
    public const string ClientId = "test-client";
    public const string Issuer = "https://issuer.test";

    private readonly SymmetricSecurityKey _key = new(RandomNumberGenerator.GetBytes(32));
    private int _tokenCount;

    public FakeIdentityProvider()
    {
        Configuration = new OpenIdConnectConfiguration
        {
            AuthorizationEndpoint = $"{Issuer}/authorize",
            EndSessionEndpoint = $"{Issuer}/logout",
            Issuer = Issuer,
            TokenEndpoint = $"{Issuer}/token",
        };
        Configuration.SigningKeys.Add(_key);
    }

    public OpenIdConnectConfiguration Configuration { get; }
    public int ExpiresIn { get; set; } = 300; // seconds
    public string? Nonce { get; set; } // of the current login
    public (HttpStatusCode StatusCode, object Body)? RefreshError { get; set; }
    public ConcurrentQueue<string> UsedRefreshTokens { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.RequestUri.Should().Be(Configuration.TokenEndpoint);
        var form = System.Web.HttpUtility.ParseQueryString(await request.Content!.ReadAsStringAsync(cancellationToken));
        form["client_id"].Should().Be(ClientId);
        form["client_secret"].Should().NotBeNullOrEmpty();
        if (form["grant_type"] == "refresh_token")
        {
            UsedRefreshTokens.Enqueue(form["refresh_token"]!);
            await Task.Delay(100, cancellationToken); // so requests sent at the same time overlap
            if (RefreshError is { } error) return new HttpResponseMessage(error.StatusCode) { Content = JsonContent.Create(error.Body) };
        }
        else
        {
            form["code_verifier"].Should().NotBeNullOrEmpty();
        }

        var number = Interlocked.Increment(ref _tokenCount); // access-1, refresh-1, access-2, ...
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { access_token = $"access-{number}", expires_in = ExpiresIn, id_token = CreateIdToken(), refresh_token = $"refresh-{number}", token_type = "Bearer" }),
        };
    }

    private string CreateIdToken() => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Audience = ClientId,
        Claims = new Dictionary<string, object> { ["nonce"] = Nonce!, ["sub"] = "subject" },
        Issuer = Issuer,
        SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256),
    });
}
