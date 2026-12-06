using Desic.Domain.Common.Interfaces;
using Desic.Infrastructure.Data.TestData.Users;
using Microsoft.Extensions.Logging;

namespace Desic.Infrastructure.Data.TestData;

public sealed class ApplicationDatabaseTestDataSeeder(ILogger<ApplicationDatabaseTestDataSeeder> logger, TestUsersSeeder testUsersSeeder) : IApplicationDatabaseTestDataSeeder
{
    private readonly ILogger<ApplicationDatabaseTestDataSeeder> _logger = logger;
    private readonly TestUsersSeeder _testUsersSeeder = testUsersSeeder;

    public async Task SeedAsync(SeedApplicationDatabaseTestOptions options, SeedApplicationDatabaseMethod defaultMethod, IReadOnlyMinimalEntity by, CancellationToken cancellationToken)
    {
        // ordering is important due to potential entity dependencies
        await SeedTestUsers(options: options.Users, defaultMethod: defaultMethod, by: by, cancellationToken: cancellationToken);
    }

    private async Task SeedTestUsers(ApplicationDatabaseSeedingTestUsersOptions? options, SeedApplicationDatabaseMethod defaultMethod, IReadOnlyMinimalEntity by, CancellationToken cancellationToken)
    {
        if (!(options?.Enabled ?? true))
        {
            _logger.LogDebug("Seeding test {TableName} is not enabled", nameof(ApplicationDbContext.Users));
            return;
        }

        await _testUsersSeeder.SeedAsync(by: by, method: options?.Method ?? defaultMethod, count: options?.Count, cancellationToken: cancellationToken);
    }
}
