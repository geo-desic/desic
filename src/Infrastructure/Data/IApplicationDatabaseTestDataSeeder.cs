using Desic.Domain.Common.Interfaces;

namespace Desic.Infrastructure.Data;

// seeds the test data (after the reference data) when enabled by configuration (Seeding:Test:Enabled), see ApplicationDatabaseSeeder;
// implemented outside the production assemblies (Infrastructure.Data.TestData) so the test data isn't shipped with the api
public interface IApplicationDatabaseTestDataSeeder
{
    // defaultMethod: the method for tables without their own (already resolved from the Test section and top level methods)
    Task SeedAsync(SeedApplicationDatabaseTestOptions options, SeedApplicationDatabaseMethod defaultMethod, IReadOnlyMinimalEntity by, CancellationToken cancellationToken);
}
