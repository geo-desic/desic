using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.Providers;
using Desic.Testing.Integration.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;
using System.Net.Http.Headers;

namespace Desic.Testing.Integration.Hosting;

public class TestWebApplicationFactory<TProgram>(string connectionString, DbProvider dbProvider) : WebApplicationFactory<TProgram> where TProgram : class
{
    private readonly string _connectionString = connectionString;

    // clients are authenticated by default
    protected override void ConfigureClient(HttpClient client)
    {
        base.ConfigureClient(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Create());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Constants.TestEnvironmentName);

        foreach (var (key, value) in TestTokens.Configuration) builder.UseSetting(key, value);

        builder.ConfigureServices(services =>
        {
            var dbContextDescriptor = services.Single(d => d.ServiceType == typeof(IDbContextOptionsConfiguration<ApplicationDbContext>));

            services.Remove(dbContextDescriptor);

            var dbConnectionDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbConnection));
            if (dbConnectionDescriptor != null)
            {
                services.Remove(dbConnectionDescriptor);
            }

            services.AddApplicationDbContext(dbProvider: dbProvider.ToString(), connectionString: _connectionString);
        });
    }
}
