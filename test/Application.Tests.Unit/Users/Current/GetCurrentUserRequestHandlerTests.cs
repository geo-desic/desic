using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Common.Interfaces;
using Desic.Application.Users;
using Desic.Application.Users.Current;
using Desic.Domain.UserIdentities;
using Desic.Domain.Users;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Moq.EntityFrameworkCore;

namespace Desic.Application.Tests.Unit.Users.Current;

public class GetCurrentUserRequestHandlerTests
{
    private static readonly ExternalIdentity _identity = new(Issuer: "https://issuer.test/", Subject: "subject");

    [Fact]
    public async Task Handle_ActiveUser_User()
    {
        // arrange
        var user = new User { Id = Guid.CreateVersion7(), Username = "username" };

        // act
        var result = await Handle(user);

        // assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new CurrentUser(Id: user.Id, Username: user.Username));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)] // deleted without being disabled first
    public async Task Handle_InactiveOrDeletedUser_UserNotActiveError(bool isActive, bool isDeleted)
    {
        // arrange
        var user = new User { Id = Guid.CreateVersion7(), Username = "username", IsActive = isActive, DeletedOn = isDeleted ? DateTime.UtcNow : null };

        // act
        var result = await Handle(user);

        // assert
        result.Error.Should().BeOfType<UserNotActiveError>();
    }

    [Fact]
    public async Task Handle_LoginNotLinked_UserNotRegisteredError() => (await Handle(user: null)).Error.Should().BeOfType<UserNotRegisteredError>();

    private static Task<Result<CurrentUser>> Handle(User? user)
    {
        var dbContext = new Mock<IApplicationDbContext>();
        dbContext.Setup(x => x.Users).ReturnsDbSet(user == null ? [] : [user]);
        dbContext.Setup(x => x.UserIdentities).ReturnsDbSet(user == null ? [] : [new UserIdentity { Issuer = _identity.Issuer, Subject = _identity.Subject, UserId = user.Id }]);
        var handler = new GetCurrentUserRequestHandler(NullLogger<GetCurrentUserRequestHandler>.Instance, dbContext.Object);
        return handler.Handle(new GetCurrentUserRequest { Identity = _identity }, TestContext.Current.CancellationToken);
    }
}
