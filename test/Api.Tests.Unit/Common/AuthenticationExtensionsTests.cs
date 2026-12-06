using AwesomeAssertions;
using Desic.Api.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Desic.Api.Tests.Unit.Common;

public class AuthenticationExtensionsTests
{
    private const string Authority = "https://issuer.test/";
    private const string Audience = "audience";
    private const string Issuer = "issuer";

    [Theory]
    [InlineData(Authority, null)]
    [InlineData(null, Issuer)]
    public void AddApiAuthentication_AudienceAndAuthorityOrIssuer_AudienceAndIssuerAlwaysValidated(string? authority, string? issuer)
    {
        // act
        var options = GetOptions(audience: Audience, authority: authority, issuer: issuer);

        // assert
        options.TokenValidationParameters.ValidateAudience.Should().BeTrue();
        options.TokenValidationParameters.ValidateIssuer.Should().BeTrue();
        options.MapInboundClaims.Should().BeFalse();
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData(null, Authority, null)]
    [InlineData(null, null, Issuer)]
    [InlineData("", Authority, null)]
    [InlineData(Audience, null, null)]
    public void AddApiAuthentication_AudienceOrIssuerNotConfigured_OptionsValidationException(string? audience, string? authority, string? issuer)
    {
        // act
        var act = () => GetOptions(audience: audience, authority: authority, issuer: issuer);

        // assert
        act.Should().Throw<OptionsValidationException>().WithMessage(AuthenticationExtensions.ConfigurationInvalidMessage);
    }

    [Fact]
    public void AddApiAuthentication_DefaultAndFallbackPolicies_RequireRegisteredUser()
    {
        // arrange
        using var serviceProvider = new ServiceCollection().AddApiAuthentication().BuildServiceProvider();

        // act
        var options = serviceProvider.GetRequiredService<IOptions<AuthorizationOptions>>().Value;

        // assert
        options.DefaultPolicy.Requirements.Should().ContainSingle(x => x is RegisteredUserRequirement); // i.e. a plain [Authorize]
        options.FallbackPolicy.Should().NotBeNull();
        options.FallbackPolicy.Requirements.Should().ContainSingle(x => x is RegisteredUserRequirement);
    }

    private static JwtBearerOptions GetOptions(string? audience, string? authority, string? issuer)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Authentication:Schemes:Bearer:ValidAudience"] = audience,
            ["Authentication:Schemes:Bearer:Authority"] = authority,
            ["Authentication:Schemes:Bearer:ValidIssuer"] = issuer,
        }.Where(x => x.Value != null)).Build();
        using var serviceProvider = new ServiceCollection()
            .AddSingleton<IConfiguration>(configuration)
            .AddLogging()
            .AddApiAuthentication()
            .BuildServiceProvider();
        return serviceProvider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme);
    }
}
