using Desic.Api.Tests.Functional.TestSupport;
using Desic.Testing.Integration.Db;
using Desic.Testing.Integration.Hosting;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Desic.Api.Tests.Functional;

public class TestWebAppDependencyTests
{
    private static OpenApiDocument? _openApiDocument; // the same for every test, so only generated once (or a few times by tests starting simultaneously)
    private readonly TestWebApplicationFactory<Program> _factory;
    protected readonly HttpClient HttpClient;
    protected readonly ITestOutputHelper? Output;
    protected IServiceProvider Services => _factory.Services;

    public TestWebAppDependencyTests(SeededAppDatabase testDatabase, ITestOutputHelper? output = null, bool authenticated = true)
    {
        _factory = new TestWebApplicationFactory<Program>(testDatabase.GetConnectionString(), testDatabase.DbProvider);
        // every response is compared to the OpenAPI document; unlike CreateClient this never follows redirects
        HttpClient = _factory.CreateDefaultClient(
            baseAddress: new Uri("https://localhost"), // to avoid https redirection warnings when using https redirection middleware
            handlers: new OpenApiContractHandler(GetOpenApiDocument));
        if (!authenticated) HttpClient.DefaultRequestHeaders.Authorization = null;
        Output = output;
    }

    private async Task<OpenApiDocument> GetOpenApiDocument()
        => _openApiDocument ??= await Services.GetRequiredKeyedService<IOpenApiDocumentProvider>("v1").GetOpenApiDocumentAsync(TestContext.Current.CancellationToken);
}
