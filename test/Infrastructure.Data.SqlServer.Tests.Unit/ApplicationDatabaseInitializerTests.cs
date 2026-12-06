using AwesomeAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Desic.Infrastructure.Data.SqlServer.Tests.Unit;

public class ApplicationDatabaseInitializerTests
{
    [Fact]
    public async Task InitializeAsync_NotEnabled_DoesNotConnect()
    {
        // arrange
        var options = new InitializeApplicationDatabaseOptions { Enabled = false, Name = "Desic" };
        var initializer = new ApplicationDatabaseInitializer(new ConfigurationBuilder().Build(), Options.Create(options), NullLogger<ApplicationDatabaseInitializer>.Instance);

        // act
        var act = () => initializer.InitializeAsync(connectionString: "not a connection string", cancellationToken: TestContext.Current.CancellationToken);

        // assert
        await act.Should().NotThrowAsync(because: "the (invalid) connection string should not be used");
    }
}
