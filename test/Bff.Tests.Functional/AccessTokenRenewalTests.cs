using AwesomeAssertions;
using Desic.Bff.Tests.Functional.TestSupport;
using System.Net;

namespace Desic.Bff.Tests.Functional;

public class AccessTokenRenewalTests : BffTests
{
    private const int Expired = 0;
    private const int ExpiresSoon = 30;

    [Fact]
    public async Task Api_SeveralRequestsWhenTokenExpiresSoon_RenewedOnceAndUsedByAll()
    {
        // arrange
        await SignInWithToken(expiresIn: ExpiresSoon);

        // act
        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Send(HttpMethod.Get, "/api/v1/me")));
        var later = await Send(HttpMethod.Get, "/api/v1/me");

        // assert
        responses.Append(later).Should().AllSatisfy(x => x.StatusCode.Should().Be(HttpStatusCode.OK));
        ForwardedTokens().Should().Equal(Enumerable.Repeat("access-2", 6));
        IdentityProvider.UsedRefreshTokens.Should().Equal("refresh-1");
        SetCookies(later).Should().BeEmpty(); // it was sent with the updated cookie
    }

    [Fact]
    public async Task Api_RenewedTokenExpiresSoon_RenewedWithNewRefreshToken()
    {
        // arrange
        await SignInWithToken(expiresIn: ExpiresSoon);
        IdentityProvider.ExpiresIn = ExpiresSoon;

        // act
        await Send(HttpMethod.Get, "/api/v1/me");
        await Send(HttpMethod.Get, "/api/v1/me");

        // assert
        IdentityProvider.UsedRefreshTokens.Should().Equal("refresh-1", "refresh-2");
        ForwardedTokens().Should().Equal("access-2", "access-3");
    }

    [Fact]
    public async Task Frontend_TokenExpired_NotRenewed()
    {
        // arrange
        await SignInWithToken(expiresIn: Expired);

        // act
        await Send(HttpMethod.Get, "/src/main.tsx");

        // assert
        IdentityProvider.UsedRefreshTokens.Should().BeEmpty();
    }

    [Fact]
    public async Task Api_SessionEndedAtIdentityProvider_Status401AndSignedOut()
    {
        // arrange
        await SignInWithToken(expiresIn: ExpiresSoon);
        IdentityProvider.RefreshError = (HttpStatusCode.BadRequest, new { error = "invalid_grant" });

        // act
        var response = await Send(HttpMethod.Get, "/api/v1/me");

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        SetCookies(response).Should().Contain(x => x.StartsWith($"{SessionCookieName}=;"));
        Destination.Requests.Should().BeEmpty();
    }

    [Theory]
    [InlineData(ExpiresSoon, HttpStatusCode.OK)] // the current token can still be used
    [InlineData(Expired, HttpStatusCode.Unauthorized)]
    public async Task Api_IdentityProviderUnavailable_StaysSignedInUntilItIsBack(int expiresIn, HttpStatusCode expectedStatusCode)
    {
        // arrange
        await SignInWithToken(expiresIn: expiresIn);
        IdentityProvider.RefreshError = (HttpStatusCode.ServiceUnavailable, "unavailable");

        // act
        var response = await Send(HttpMethod.Get, "/api/v1/me");
        IdentityProvider.RefreshError = null;
        var later = await Send(HttpMethod.Get, "/api/v1/me");

        // assert
        response.StatusCode.Should().Be(expectedStatusCode);
        later.StatusCode.Should().Be(HttpStatusCode.OK);
        ForwardedTokens().Last().Should().Be("access-2");
    }

    private async Task SignInWithToken(int expiresIn)
    {
        IdentityProvider.ExpiresIn = expiresIn;
        await SignIn();
        IdentityProvider.ExpiresIn = 300;
    }

    private IEnumerable<string> ForwardedTokens() => Destination.Requests.Select(x => x.Headers.Authorization!.Parameter!);
}
