using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Common.Interfaces;
using Desic.Application.Users;
using Desic.Application.Users.Current;
using Desic.Domain.UserIdentities;
using Desic.Domain.Users;
using Desic.Infrastructure.Data.TestData.Users;
using Desic.Testing.Integration.Db;
using DispatchR;
using Microsoft.Extensions.DependencyInjection;

namespace Desic.Application.Tests.Integration.Users.Current;

public class GetCurrentUserRequestHandlerTests(SeededAppDatabase testDatabase) : TestHostDependencyTests(testDatabase), IClassFixture<SeededAppDatabase>
{
    private const string Issuer = "https://issuer.test/";

    [Fact]
    public async Task GetCurrentUserRequestSend_ActiveUser_User()
    {
        // arrange
        var user = TestUsers.User01Active;
        await Link("active", user);

        // act
        var result = await Send("active");

        // assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new CurrentUser(Id: user.Id, Username: user.Username));
    }

    [Fact]
    public async Task GetCurrentUserRequestSend_InactiveUser_UserNotActiveError()
    {
        await Link("inactive", TestUsers.User02Inactive);
        (await Send("inactive")).Error.Should().BeOfType<UserNotActiveError>();
    }

    [Fact]
    public async Task GetCurrentUserRequestSend_SoftDeletedUser_UserNotActiveError()
    {
        await Link("deleted", TestUsers.User03DeletedInactive);
        (await Send("deleted")).Error.Should().BeOfType<UserNotActiveError>();
    }

    [Fact]
    public async Task GetCurrentUserRequestSend_SubjectLinkedForAnotherIssuer_UserNotRegisteredError()
    {
        await Link("another-issuer", TestUsers.User01Active);
        (await Send("another-issuer", issuer: "https://another-issuer.test/")).Error.Should().BeOfType<UserNotRegisteredError>();
    }

    private async Task Link(string subject, User user)
    {
        await using var scope = ServiceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        dbContext.UserIdentities.Add(new UserIdentity { Id = dbContext.CreateSequentialGuid(), Issuer = Issuer, Subject = subject, UserId = user.Id });
        await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    private async Task<Result<CurrentUser>> Send(string subject, string issuer = Issuer)
    {
        await using var scope = ServiceProvider.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        return await mediator.Send(new GetCurrentUserRequest { Identity = new ExternalIdentity(Issuer: issuer, Subject: subject) }, TestContext.Current.CancellationToken);
    }
}
