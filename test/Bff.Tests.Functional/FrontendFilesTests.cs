using AwesomeAssertions;
using Desic.Bff.Tests.Functional.TestSupport;
using System.Net;

namespace Desic.Bff.Tests.Functional;

// the built frontend, as when deployed (the files are in TestSupport/wwwroot)
public class FrontendFilesTests() : BffTests(useFrontendFiles: true)
{
    [Theory]
    [InlineData("/")]
    [InlineData("/?signin=failed")]
    [InlineData("/index.html")]
    [InlineData("/path/of/the/frontend")]
    public async Task Page_NotSignedIn_IndexHtmlThatIsCheckedForNewVersions(string path)
    {
        // act
        var response = await Send(HttpMethod.Get, path, site: "none");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("text/html");
        response.Headers.CacheControl!.ToString().Should().Be("no-cache");
        (await response.Content.ReadAsStringAsync(CancellationToken)).Should().Contain("test frontend");
        Destination.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task Asset_NotSignedIn_CachedPermanently()
    {
        // act
        var response = await Send(HttpMethod.Get, "/assets/index-hash.js");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("text/javascript");
        response.Headers.CacheControl!.ToString().Should().Be("public, max-age=31536000, immutable");
    }

    [Fact]
    public async Task Asset_Missing_Status404InsteadOfIndexHtml()
    {
        // act
        var response = await Send(HttpMethod.Get, "/assets/index-old.js");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Headers.CacheControl.Should().BeNull();
    }

    [Fact]
    public async Task Api_NotSignedIn_Status401InsteadOfIndexHtml()
    {
        // act
        var response = await Send(HttpMethod.Get, "/api/v1/me");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Api_SignedIn_Forwarded()
    {
        // arrange
        await SignIn();

        // act
        var response = await Send(HttpMethod.Get, "/api/v1/me");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        Destination.Requests.Should().ContainSingle().Which.RequestUri.Should().Be($"{ApiAddress}/v1/me");
    }
}
