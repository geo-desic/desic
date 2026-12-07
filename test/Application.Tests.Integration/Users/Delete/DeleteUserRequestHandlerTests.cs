using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Common.Infrastructure;
using Desic.Application.Common.Interfaces;
using Desic.Application.Users.Access.AddRole;
using Desic.Application.Users.Create;
using Desic.Application.Users.Current;
using Desic.Application.Users.Delete;
using Desic.Application.Users.Get;
using Desic.Domain.Authorization;
using Desic.Domain.Roles;
using Desic.Domain.UserIdentities;
using Desic.Infrastructure.Data.TestData.Users;
using Desic.Testing.Integration.Db;
using DispatchR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Desic.Application.Tests.Integration.Users.Delete;

public class DeleteUserRequestHandlerTests(SeededAppDatabase testDatabase) : TestHostDependencyTests(testDatabase), IClassFixture<SeededAppDatabase>
{
    private static readonly CurrentUser _administrator = new(Id: TestUsers.User01Active.Id, Username: TestUsers.User01Active.Username, Permissions: Permissions.All) { IsAdministrator = true };

    [Fact]
    public async Task Send_UserExists_SoftDeletedAndUsernameReserved()
    {
        // arrange
        const string username = "delete-exists";
        var id = (await Create(username)).Value.Id;

        // act
        var result = await Delete(id);

        // assert
        result.IsSuccess.Should().BeTrue();
        (await Run(x => x.Send(new GetUserByIdRequest { Id = id }, TestContext.Current.CancellationToken))).Error.Should().BeOfType<NotFoundError>();
        (await Delete(id)).Error.Should().BeOfType<NotFoundError>();
        (await Create(username)).Error.Should().BeOfType<ConflictError>();
        await using var scope = ServiceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var stored = await dbContext.Users.IgnoreSoftDeleteFilter().SingleAsync(x => x.Id == id, TestContext.Current.CancellationToken);
        stored.Username.Should().Be(username);
        stored.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task Send_LastAdministrator_ConflictErrorUntilAnotherCanSignIn()
    {
        // arrange
        var (userId, otherId) = (TestUsers.User04Active.Id, TestUsers.User05Active.Id);
        await MakeAdministrator(userId);

        // act and assert
        (await Delete(userId)).Error.Should().BeOfType<ConflictError>();
        await MakeAdministrator(otherId);
        (await Delete(userId)).IsSuccess.Should().BeTrue();
        (await Delete(otherId)).Error.Should().BeOfType<ConflictError>(); // the deleted one, who still has the role, doesn't count
    }

    private Task<Result<CreateUserResult>> Create(string username) => Run(x => x.Send(new CreateUserRequest { Model = new CreateUser { Username = username } }, TestContext.Current.CancellationToken));
    private Task<Result<Success>> Delete(Guid id) => Run(x => x.Send(new DeleteUserRequest { CurrentUser = _administrator, Id = id }, TestContext.Current.CancellationToken));

    // one who can sign in
    private async Task MakeAdministrator(Guid userId)
    {
        (await Run(x => x.Send(new AddUserRoleRequest { CurrentUser = _administrator, RoleId = SystemRoles.Administrator.Id, UserId = userId }, TestContext.Current.CancellationToken))).IsSuccess.Should().BeTrue();
        await using var scope = ServiceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        dbContext.UserIdentities.Add(new UserIdentity { Id = dbContext.CreateSequentialGuid(), Issuer = "https://issuer.test/", Subject = $"{userId}", UserId = userId });
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    // each request gets its own scope, as in the Api
    private async Task<T> Run<T>(Func<IMediator, Task<T>> send)
    {
        await using var scope = ServiceProvider.CreateAsyncScope();
        return await send(scope.ServiceProvider.GetRequiredService<IMediator>());
    }
}
