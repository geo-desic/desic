using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Domain.EntityTypes;
using Desic.Domain.Labels;
using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.EntityTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Testing;

namespace Desic.Infrastructure.Tests.Unit.Data.EntityTypes;

// note: the in memory sqlite provider used because the efcore one does not support DbSet<T>.ExecuteDelete which is used by the seeder
public class EntityTypesSeederTests : ApplicationDbContextImSqliteDependencyTests
{
    private readonly FakeLogger<EntityTypesSeeder> _logger = new();
    private readonly Label _by = SystemLabels.System.ToEntity();
    private readonly DbSet<EntityType> _dbSet;
    private readonly EntityType _seededEntity = SystemEntityTypes.Unspecified.ToEntity();

    private const int LogEventId = LogEvents.SeedEntityTypes;
    private const string TableName = nameof(ApplicationDbContext.EntityTypes);

    public EntityTypesSeederTests()
    {
        _dbSet = DbContext.EntityTypes;
    }

    [Theory]
    [InlineData(SeedApplicationDatabaseMethod.Fast)]
    [InlineData(SeedApplicationDatabaseMethod.Full)]
    public async Task SeedAsync_SpecifiedSeedingMethodWithNoExistingEntities_AllReferencedEntitiesSeeded(SeedApplicationDatabaseMethod method)
    {
        // arrange
        var expected = ExpectedEntities();
        var seeder = new EntityTypesSeeder(context: DbContext, logger: _logger);

        // act
        var result = await seeder.SeedAsync(method: method, cancellationToken: TestContext.Current.CancellationToken);

        // assert
        _logger.LogMessageExists($"^Seeded {TableName}", eventId: LogEventId).Should().BeTrue();
        result.Deletes.Should().Be(0);
        result.Inserts.Should().Be(expected.Count);
        result.ReferenceCount.Should().Be(expected.Count);
        result.Updates.Should().Be(0);
        _dbSet.AsEnumerable().Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task SeedAsync_SeedingMethodFastWithExistingEntity_SkipsSeeding()
    {
        // arrange
        // seed one so fast method should skip seeding altogether
        await Setup(seededEntity: _seededEntity);
        var seeder = new EntityTypesSeeder(context: DbContext, logger: _logger);

        // act
        var result = await seeder.SeedAsync(method: SeedApplicationDatabaseMethod.Fast, cancellationToken: TestContext.Current.CancellationToken);

        // assert
        _logger.LogMessageExists($"^Skipping {TableName} as it already has records$", eventId: LogEventId).Should().BeTrue();
        result.Deletes.Should().Be(0);
        result.Inserts.Should().Be(0);
        result.ReferenceCount.Should().Be(0);
        result.Updates.Should().Be(0);
    }

    [Fact]
    public async Task SeedAsync_SeedingMethodFullWithExistingEntityThatIsCorrect_AllOtherReferencedEntitiesSeeded()
    {
        // arrange
        // seed one that is already correct (i.e. does not need to be updated or deleted)
        await Setup(seededEntity: _seededEntity);
        var expected = ExpectedEntities();
        var seeder = new EntityTypesSeeder(context: DbContext, logger: _logger);

        // act
        var result = await seeder.SeedAsync(method: SeedApplicationDatabaseMethod.Full, cancellationToken: TestContext.Current.CancellationToken);

        // assert
        _logger.LogMessageExists($"^Seeded {TableName}", eventId: LogEventId).Should().BeTrue();
        result.Deletes.Should().Be(0);
        result.Inserts.Should().Be(expected.Count - 1);
        result.ReferenceCount.Should().Be(expected.Count);
        result.Updates.Should().Be(0);
        _dbSet.AsEnumerable().Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task SeedAsync_SeedingMethodFullWithExistingEntityThatNeedsToBeUpdated_PerformsUpdateAndAllOtherReferencedEntitiesSeeded()
    {
        // arrange
        // seed one that needs to be updated
        _seededEntity.Name = "NeedsToBeUpdated";
        await Setup(seededEntity: _seededEntity);
        var expected = ExpectedEntities();
        var seeder = new EntityTypesSeeder(context: DbContext, logger: _logger);

        // act
        var result = await seeder.SeedAsync(method: SeedApplicationDatabaseMethod.Full, cancellationToken: TestContext.Current.CancellationToken);

        // assert
        _logger.LogMessageExists($"^Seeded {TableName}", eventId: LogEventId).Should().BeTrue();
        result.Deletes.Should().Be(0);
        result.Inserts.Should().Be(expected.Count - 1);
        result.ReferenceCount.Should().Be(expected.Count);
        result.Updates.Should().Be(1);
        _dbSet.AsEnumerable().Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task SeedAsync_SeedingMethodFullWithExistingEntityThatNeedsToBeDeleted_PerformsDeleteAndAllOtherReferencedEntitiesSeeded()
    {
        // arrange
        // seed one that needs to be deleted
        var seededEntity = new EntityType { Id = Guid.AllBitsSet, Key = "zzzz", Name = "NeedsToBeDeleted" };
        await Setup(seededEntity: seededEntity);
        var expected = ExpectedEntities();
        var seeder = new EntityTypesSeeder(context: DbContext, logger: _logger);

        // act
        var result = await seeder.SeedAsync(method: SeedApplicationDatabaseMethod.Full, cancellationToken: TestContext.Current.CancellationToken);

        // assert
        _logger.LogMessageExists($"^Seeded {TableName}", eventId: LogEventId).Should().BeTrue();
        result.Deletes.Should().Be(1);
        result.Inserts.Should().Be(expected.Count);
        result.ReferenceCount.Should().Be(expected.Count);
        result.Updates.Should().Be(0);
        _dbSet.AsEnumerable().Should().BeEquivalentTo(expected);
    }

    public static List<EntityType> ExpectedEntities()
    {
        return [.. SystemEntityTypes.AllAsEntities()];
    }

    private async Task Setup(EntityType? seededEntity = null)
    {
        if (seededEntity != null)
        {
            _dbSet.Add(seededEntity);
            await DbContext.SaveChangesAsync(cancellationToken: TestContext.Current.CancellationToken);
        }
    }
}
