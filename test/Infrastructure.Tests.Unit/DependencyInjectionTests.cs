using AwesomeAssertions;
using Desic.Application.Common.Interfaces;
using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.Interceptors;
using DispatchR.Abstractions.Send;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Desic.Infrastructure.Tests.Unit;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_ToServiceCollection_RegistersExpectedServices()
    {
        // arrange
        var serviceCollection = NewServiceCollection();

        // act
        serviceCollection.AddInfrastructure();

        // assert
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(IApplicationDbContext)).Should().NotBeNull();
        // the services the ApplicationDbContext interceptors depend on
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(AuditingInterceptor)).Should().NotBeNull();
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(ICurrentActor)).Should().NotBeNull();
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(TimeProvider)).Should().NotBeNull();
        // at least one request handler is registered
        serviceCollection.SingleOrDefault(d => d.ServiceType == typeof(IRequestHandler<SeedApplicationDatabaseRequest, Task>)).Should().NotBeNull();
        // at least one IOptions is registered
        var serviceProvider = serviceCollection.BuildServiceProvider(); // can't validate IOptions<T> until service provider is built
        serviceProvider.GetService<IOptions<SeedApplicationDatabaseOptions>>().Should().NotBeNull();
    }

    private static IServiceCollection NewServiceCollection()
    {
        var result = new ServiceCollection();
        result.AddSingleton<IConfiguration>(NewConfiguration());
        return result;
    }

    private static IConfigurationRoot NewConfiguration()
    {
        return new ConfigurationBuilder().AddInMemoryCollection([]).Build();
    }
}
