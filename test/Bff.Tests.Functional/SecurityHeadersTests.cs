using AwesomeAssertions;
using Desic.Bff.Tests.Functional.TestSupport;
using System.Net;

namespace Desic.Bff.Tests.Functional;

public class SecurityHeadersTests() : BffTests(useFrontendFiles: true)
{
    [Theory]
    [InlineData("/", HttpStatusCode.OK)]
    [InlineData("/assets/index-hash.js", HttpStatusCode.OK)]
    [InlineData("/assets/missing.js", HttpStatusCode.NotFound)]
    [InlineData("/api/v1/me", HttpStatusCode.Unauthorized)]
    [InlineData("/bff/login", HttpStatusCode.Redirect)]
    public async Task Response_Always_HasSecurityHeaders(string path, HttpStatusCode expectedStatusCode)
    {
        // act
        var response = await Send(HttpMethod.Get, path);

        // assert
        response.StatusCode.Should().Be(expectedStatusCode);
        AssertHeaders(response);
        response.Headers.GetValues("Strict-Transport-Security").Should().Equal("max-age=2592000");
    }

    [Fact]
    public async Task Response_ForwardedWithTheSameHeaders_Replaced()
    {
        // arrange
        await SignIn();
        Destination.ResponseHeaders["Content-Security-Policy"] = "default-src *";
        Destination.ResponseHeaders["X-Content-Type-Options"] = "nosniff";

        // act
        var response = await Send(HttpMethod.Get, "/api/v1/me");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        AssertHeaders(response);
    }

    [Theory]
    [InlineData(false, "/api/v1/me", HttpStatusCode.Unauthorized)]
    [InlineData(true, "/api/v1/me", HttpStatusCode.OK)]
    [InlineData(true, "/API/v1/me", HttpStatusCode.OK)]
    public async Task ApiResponse_WithoutCacheControl_NotStored(bool signedIn, string path, HttpStatusCode expectedStatusCode)
    {
        // arrange
        if (signedIn) await SignIn();

        // act
        var response = await Send(HttpMethod.Get, path);

        // assert
        response.StatusCode.Should().Be(expectedStatusCode);
        response.Headers.GetValues("Cache-Control").Should().Equal("no-store");
    }

    [Fact]
    public async Task ApiResponse_WithCacheControl_Kept()
    {
        // arrange
        await SignIn();
        Destination.ResponseHeaders["Cache-Control"] = "private, max-age=60";

        // act
        var response = await Send(HttpMethod.Get, "/api/v1/iso3166-countries");

        // assert
        response.Headers.CacheControl!.ToString().Should().Be("max-age=60, private");
    }

    private static void AssertHeaders(HttpResponseMessage response)
    {
        response.Headers.GetValues("Content-Security-Policy").Should().Equal(SecurityHeaders.ContentSecurityPolicy);
        response.Headers.GetValues("X-Content-Type-Options").Should().Equal("nosniff");
    }
}
