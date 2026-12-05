using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Users.Create;
using Desic.Domain.Users.Test;
using Desic.Testing.Integration.Db;
using DispatchR;
using Microsoft.Extensions.DependencyInjection;

namespace Desic.Application.Tests.Integration.Users.Create;

public class CreateUserRequestHandlerTests(SeededAppDatabase testDatabase) : TestHostDependencyTests(testDatabase), IClassFixture<SeededAppDatabase>
{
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
}
