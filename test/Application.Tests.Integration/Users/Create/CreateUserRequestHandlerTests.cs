using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Common.Interfaces;
using Desic.Application.Users.Create;
using Desic.Domain.Users;
using Desic.Infrastructure.Data.TestData.Users;
using Desic.Testing.Integration;
using Desic.Testing.Integration.Db;
using DispatchR;
using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Desic.Application.Tests.Integration.Users.Create;

public class CreateUserRequestHandlerTests(SeededAppDatabase testDatabase) : TestHostDependencyTests(testDatabase), IClassFixture<SeededAppDatabase>
{
    [Fact]
    public async Task CreateUserRequestSend_InvalidUsername_ValidationErrorAndUserNotCreated()
    {
        // arrange
        const string username = "invalid username"; // contains space character
        var mediator = ServiceProvider.GetRequiredService<IMediator>();
        var request = new CreateUserRequest { Model = new CreateUser { Username = username } };

        // act
        var result = await mediator.Send(request: request, cancellationToken: TestContext.Current.CancellationToken);

        // assert
        // validated by the ValidationBehavior mediator pipeline before reaching the handler
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ValidationError>().Which.Failures.Should().ContainKey(nameof(CreateUser.Username));
        var dbContext = ServiceProvider.GetRequiredService<IApplicationDbContext>();
        (await dbContext.Users.AnyAsync(x => x.Username == username, TestContext.Current.CancellationToken)).Should().BeFalse();
    }

    [Fact]
    public async Task CreateUserRequestSend_UsernameOfSoftDeletedUser_ConflictError()
    {
        // arrange
        var mediator = ServiceProvider.GetRequiredService<IMediator>();
        var request = new CreateUserRequest { Model = new CreateUser { Username = TestUsers.User03DeletedInactive.Username } }; // exists (soft deleted) in seeded data

        // act
        var result = await mediator.Send(request: request, cancellationToken: TestContext.Current.CancellationToken);

        // assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<ConflictError>();
    }

    [Fact]
    public async Task CreateUserRequestSend_ConcurrentRequestsWithSameUsername_OneSuccessAndOthersConflictError()
    {
        // arrange
        const int concurrentRequestCount = 5;
        const string username = "concurrent-username";

        // act
        var results = await Task.WhenAll(Enumerable.Range(0, concurrentRequestCount).Select(async _ =>
        {
            await using var scope = ServiceProvider.CreateAsyncScope(); // separate scope (and DbContext) per request
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            return await mediator.Send(request: new CreateUserRequest { Model = new CreateUser { Username = username } }, cancellationToken: TestContext.Current.CancellationToken);
        }));

        // assert
        results.Should().ContainSingle(x => x.IsSuccess);
        results.Where(x => !x.IsSuccess).Should().AllSatisfy(x => x.Error.Should().BeOfType<ConflictError>());
    }

    [Fact]
    public async Task SaveChanges_DuplicateUsername_UniqueConstraintExceptionWithUsernameConstraintProperty()
    {
        // arrange
        // CreateUserRequestHandler relies on the provider specific exception processor identifying the violated username index
        await using var scope = ServiceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var user = new User { Id = dbContext.CreateSequentialGuid(), Username = TestUsers.User01Active.Username }; // exists in seeded data
        // the audit values are filled in by the AuditingInterceptor when saving
        dbContext.Users.Add(user);

        // act
        var act = () => dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        // assert
        var exception = await act.Should().ThrowAsync<UniqueConstraintException>();
        if (DbProvider == DbProvider.Sqlite)
        {
            // sqlite error messages do not identify the violated index, so the constraint properties may not be populated
            (exception.Which.ConstraintProperties is null || exception.Which.ConstraintProperties.Contains(nameof(User.Username))).Should().BeTrue();
        }
        else
        {
            exception.Which.ConstraintProperties.Should().Contain(nameof(User.Username));
        }
    }
}
