using Desic.Infrastructure.Data.TestData.Users;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Desic.Infrastructure.Data.TestData;

public static class DependencyInjection
{
    // lets ApplicationDatabaseSeeder seed the test data (only when enabled by configuration: Seeding:Test:Enabled); scoped like the ApplicationDbContext they use
    public static IServiceCollection AddTestDataSeeding(this IServiceCollection services)
    {
        services.TryAddScoped<IApplicationDatabaseTestDataSeeder, ApplicationDatabaseTestDataSeeder>();
        services.TryAddScoped<TestUsersSeeder>();
        return services;
    }
}
