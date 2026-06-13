using AwesomeAssertions;
using Desic.Api.Common;
using Desic.Api.Tests.Functional.TestSupport;
using Desic.Testing.Integration.Db;
using Desic.Testing.Integration.Hosting;
using Desic.Testing.Integration.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace Desic.Api.Tests.Functional.Controllers.V1;

public sealed class GlobalExceptionHandlerFunctionalTests : IClassFixture<SeededAppDatabase>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _httpClient;
    private readonly ITestOutputHelper _output;
    private const string RequestUri = "/test/exception";

    public GlobalExceptionHandlerFunctionalTests(SeededAppDatabase testDatabase, ITestOutputHelper output)
    {
        _factory = new TestWebApplicationFactory<Program>(testDatabase.GetConnectionString(), testDatabase.DbProvider)
            .WithWebHostBuilder(builder =>
            {
                // register the test-only throwing controller into the host so an unhandled exception can be triggered over http
                builder.ConfigureTestServices(services => services.AddControllers().AddApplicationPart(typeof(TestExceptionController).Assembly));
            });
        _httpClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost"), // to avoid https redirection warnings when using https redirection middleware
        });
        _output = output;
    }

    [Fact]
    public async Task UnhandledException_Status500WithProblemDetailsAndNoLeakedDetails()
    {
        // arrange
        var expectedStatusCode = HttpStatusCode.InternalServerError;
        var request = new FluentHttpRequest(HttpMethod.Get, RequestUri);

        // act
        var response = await _httpClient.SendAsyncAndReadResponseAsJson<ProblemDetails>(request: request, output: _output);

        // assert
        response.StatusCode.Should().Be(expectedStatusCode);
        response.Content.Should().NotBeNull();
        response.Content.Status.Should().Be((int)expectedStatusCode);
        // the test host runs in the "Test" environment (not Development), so exception details must not be leaked
        response.Content.Detail.Should().Be(GlobalExceptionHandler.GenericDetail);
        response.Content.Extensions.Should().ContainKey(GlobalExceptionHandler.ExtensionTraceIdKey);
        response.Content.Extensions.Should().NotContainKey(GlobalExceptionHandler.ExtensionExceptionTypeKey);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
        _factory.Dispose();
        GC.SuppressFinalize(this);
    }
}
