using AwesomeAssertions;
using Desic.Bff.Tests.Functional.TestSupport;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Web;

namespace Desic.Bff.Tests.Functional;

public class SessionTests : BffTests
{
    [Theory]
    [InlineData("/bff/login", "/")]
    [InlineData("/bff/login?returnUrl=/countries?x=1", "/countries?x=1")]
    [InlineData("/bff/login?returnUrl=https://other.test", "/")]
    [InlineData("/bff/login?returnUrl=//other.test", "/")]
    [InlineData("/bff/login?returnUrl=/%5Cother.test", "/")]
    public async Task Login_ReturnUrl_OnlyReturnsToThisSite(string loginPath, string expectedLocation)
    {
        // act
        var response = await SignIn(loginPath);

        // assert
        response.Headers.Location!.OriginalString.Should().Be(expectedLocation);
    }

    [Fact]
    public async Task Login_SignedIn_CookieIsProtected()
    {
        // act
        var response = await SignIn();

        // assert
        var cookies = SetCookies(response).Where(x => x.StartsWith(SessionCookieName)).ToList();
        cookies.Should().NotBeEmpty().And.AllSatisfy(x => x.Should().Contain("; path=/").And.Contain("; secure").And.Contain("; samesite=strict").And.Contain("; httponly").And.NotContain("domain="));
    }

    [Fact]
    public async Task Login_FailedAtIdentityProvider_RedirectsToFrontend()
    {
        // act
        var response = await Client.GetAsync("/signin-oidc?error=access_denied&state=invalid", CancellationToken);

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.OriginalString.Should().Be("/?signin=failed");
    }

    [Fact]
    public async Task Logout_SignedIn_SessionEndedHereAndAtIdentityProvider()
    {
        // arrange
        await SignIn();

        // act
        var response = await Send(HttpMethod.Post, "/bff/logout");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.GetLeftPart(UriPartial.Path).Should().Be(IdentityProvider.Configuration.EndSessionEndpoint);
        HttpUtility.ParseQueryString(response.Headers.Location.Query)["id_token_hint"].Should().NotBeNullOrEmpty();
        (await Send(HttpMethod.Get, "/api/v1/me")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Logout_NotSignedIn_RedirectsToFrontend()
    {
        // act
        var response = await Send(HttpMethod.Post, "/bff/logout");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location!.OriginalString.Should().Be("/");
    }

    [Theory]
    [InlineData("", ApiAddress, "*Authentication is not configured*")]
    [InlineData("test-secret", "", "*Api:Address*")]
    public void Startup_ConfigurationMissing_Throws(string clientSecret, string apiAddress, string expectedMessage)
    {
        // arrange
        using var factory = CreateFactory(clientSecret: clientSecret, apiAddress: apiAddress);

        // act
        var act = () => factory.CreateClient(new WebApplicationFactoryClientOptions());

        // assert
        act.Should().Throw<InvalidOperationException>().WithMessage(expectedMessage);
    }

    [Theory]
    [InlineData("/v1/healthz/live")]
    [InlineData("/v1/healthz/ready")]
    public async Task HealthCheck_NotSignedIn_AnsweredByTheBff(string path)
    {
        // act
        var response = await Client.GetAsync(path, CancellationToken);

        // assert
        (await response.Content.ReadAsStringAsync(CancellationToken)).Should().Be("Healthy");
        Destination.Requests.Should().BeEmpty();
    }
}
