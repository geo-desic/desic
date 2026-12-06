using AwesomeAssertions;
using Desic.Testing.Integration.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.OpenApi;
using System.Net;

namespace Desic.Api.Tests.Functional;

// uses the api's own startup without a database (none of these requests need one)
public sealed class OpenApiTests : IDisposable
{
    private const string DocumentUri = "/openapi/v1.json";
    private const string SwaggerUiUri = "/swagger/index.html";

    private readonly WebApplicationFactory<Program> _factory = new();

    [Fact]
    public async Task Document_Development_ValidAndDescribesApi()
    {
        // arrange
        using var httpClient = CreateClient("Development");

        // act
        var json = await httpClient.GetStringAsync(DocumentUri, TestContext.Current.CancellationToken);

        // assert
        var (document, diagnostic) = OpenApiDocument.Parse(json, OpenApiConstants.Json);
        diagnostic!.Errors.Should().BeEmpty();
        document.Should().NotBeNull();
        document.Paths.Keys.Should().Contain(["/v1/EntityTypes", "/v1/Iso3166Countries", "/v1/Me", "/v1/Users", "/v1/Users/{id}"]);
        // the transformers are registered (see their unit tests for details)
        document.Components!.SecuritySchemes.Should().ContainKey("Bearer");
        document.Components.Schemas.Should().ContainKey("User").And.NotContainKey("UserModel");
        document.Paths["/v1/Users"].Operations![HttpMethod.Post].Responses!.Keys.Should().Equal("201", "400", "401", "403", "409");
    }

    [Fact]
    public async Task SwaggerUi_Development_Status200Ok()
    {
        // arrange
        using var httpClient = CreateClient("Development");

        // act
        using var response = await httpClient.GetAsync(SwaggerUiUri, TestContext.Current.CancellationToken);

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData(DocumentUri)]
    [InlineData(SwaggerUiUri)]
    public async Task Request_Production_Status401(string requestUri)
    {
        // arrange
        using var httpClient = CreateClient("Production");

        // act
        using var response = await httpClient.GetAsync(requestUri, TestContext.Current.CancellationToken);

        // assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized); // same as any unknown route
    }

    public void Dispose() => _factory.Dispose();

    private HttpClient CreateClient(string environment)
        => _factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            foreach (var (key, value) in TestTokens.Configuration) builder.UseSetting(key, value); // startup requires authentication settings
        }).CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri("https://localhost") });
}
