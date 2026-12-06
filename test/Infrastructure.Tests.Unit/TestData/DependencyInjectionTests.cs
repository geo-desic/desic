using AwesomeAssertions;
using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.TestData;
using Desic.Infrastructure.Data.TestData.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Desic.Infrastructure.Tests.Unit.TestData;

public class DependencyInjectionTests
{
    [Fact]
    public void AddTestDataSeeding_ToServiceCollection_RegistersExpectedServices()
    {
        // arrange
        var serviceCollection = new ServiceCollection();

        // act
        serviceCollection.AddTestDataSeeding();

        // assert
        serviceCollection.Should().ContainSingle(d => d.ServiceType == typeof(IApplicationDatabaseTestDataSeeder))
            .Which.Should().Match<ServiceDescriptor>(d => d.ImplementationType == typeof(ApplicationDatabaseTestDataSeeder) && d.Lifetime == ServiceLifetime.Scoped);
        serviceCollection.Should().ContainSingle(d => d.ServiceType == typeof(TestUsersSeeder)).Which.Lifetime.Should().Be(ServiceLifetime.Scoped);
    }
}
