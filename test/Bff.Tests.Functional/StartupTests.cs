using AwesomeAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;

namespace Desic.Bff.Tests.Functional;

// without WebApplicationFactory: when startup fails it sometimes throws an ObjectDisposedException instead of the actual exception
public class StartupTests
{
    private const string ConfigSection = "Authentication:Schemes:OpenIdConnect";

    [Theory]
    [InlineData("Authority")]
    [InlineData("ClientId")]
    [InlineData("ClientSecret")]
    public async Task Start_AuthenticationSettingMissing_Throws(string missingSetting)
    {
        // arrange
        var settings = new Dictionary<string, string?>
        {
            [$"{ConfigSection}:Authority"] = "https://issuer.test",
            [$"{ConfigSection}:ClientId"] = "test-client",
            [$"{ConfigSection}:ClientSecret"] = "test-secret",
        };
        settings[$"{ConfigSection}:{missingSetting}"] = "";
        var builder = CreateBuilder(settings);
        builder.Services.AddBffAuthentication();
        await using var app = builder.Build();

        // act
        var act = () => app.StartAsync(TestContext.Current.CancellationToken);

        // assert
        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage(AuthenticationExtensions.ConfigurationInvalidMessage);
    }

    [Fact]
    public async Task MapApi_AddressMissing_Throws()
    {
        // arrange
        await using var app = CreateBuilder([]).Build();

        // act
        var act = () => app.MapApi();

        // assert
        act.Should().Throw<InvalidOperationException>().WithMessage($"*{Forwarding.ConfigKeyApiAddress}");
    }

    private static WebApplicationBuilder CreateBuilder(Dictionary<string, string?> settings)
    {
        var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
        builder.Configuration.AddInMemoryCollection(settings);
        builder.WebHost.UseTestServer();
        return builder;
    }
}
