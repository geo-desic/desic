using AwesomeAssertions;
using Desic.Application.Common;
using Desic.Application.Common.Interfaces;
using Desic.Application.Users.Create;
using Desic.Shared.Extensions;
using EntityFramework.Exceptions.Common;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Moq.EntityFrameworkCore;

namespace Desic.Application.Tests.Unit.Users.Create;

public class CreateUserRequestHandlerTests
{
    private readonly ILogger<CreateUserRequestHandler> _logger = NullLogger<CreateUserRequestHandler>.Instance;
    private readonly Mock<IApplicationDbContext> _dbContext = new();
    private readonly IValidator<CreateUser> _validator = new CreateUserValidator();

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_ValidRequestReturnResultFalse_SuccessResultWithCreatedUser(bool returnResult)
    {
        // arrange
        var expectedId = 1.ToGuid();
        Setup(createSequentialGuidResult: expectedId);
        var handler = new CreateUserRequestHandler(logger: _logger, dbContext: _dbContext.Object, validator: _validator);
        var request = new CreateUserRequest
        {
            Model = new CreateUser { Username = "username" },
            ReturnRepresentation = returnResult,
        };

        // act
        var result = await handler.Handle(request, TestContext.Current.CancellationToken);

        // assert
        result.IsSuccess.Should().BeTrue();
        _dbContext.Verify(x => x.Users.Add(It.IsAny<Domain.Users.User>()), Times.Once());
        _dbContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once());
        result.Value.Should().NotBeNull();
        result.Value.Id.Should().Be(expectedId);
        if (returnResult)
        {
            result.Value.Model.Should().NotBeNull();
            result.Value.Model.Username.Should().Be(request.Model.Username);
        }
    }

    [Fact]
    public async Task Handle_InvalidUsername_FailureResult()
    {
        // arrange
        Setup();
        var handler = new CreateUserRequestHandler(logger: _logger, dbContext: _dbContext.Object, validator: _validator);
        var request = new CreateUserRequest
        {
            Model = new CreateUser { Username = "invalid username" }, // contains space character
        };

        // act
        var result = await handler.Handle(request, TestContext.Current.CancellationToken);

        // assert
        result.IsSuccess.Should().BeFalse();
        _dbContext.Verify(x => x.Users.Add(It.IsAny<Domain.Users.User>()), Times.Never());
        _dbContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never());
    }

    [Fact]
    public async Task Handle_UsernameExists_FailureResult()
    {
        // arrange
        var username = "username";
        Setup(usernameSeed: username);
        var handler = new CreateUserRequestHandler(logger: _logger, dbContext: _dbContext.Object, validator: _validator);
        var request = new CreateUserRequest
        {
            Model = new CreateUser { Username = username },
        };

        // act
        var result = await handler.Handle(request, TestContext.Current.CancellationToken);

        // assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().BeOfType<ConflictError>();
        _dbContext.Verify(x => x.Users.Add(It.IsAny<Domain.Users.User>()), Times.Never());
        _dbContext.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)] // some providers (e.g. sqlite) do not identify the violated constraint
    public async Task Handle_UsernameUniqueConstraintViolatedOnSave_ConflictFailureResult(bool constraintIdentified)
    {
        // arrange
        // simulates a concurrent request creating the same username after the existence check but before saving
        Setup();
        var exception = NewUniqueConstraintException(constraintIdentified ? [nameof(Domain.Users.User.Username)] : null);
        _dbContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(exception);
        var handler = new CreateUserRequestHandler(logger: _logger, dbContext: _dbContext.Object, validator: _validator);
        var request = new CreateUserRequest
        {
            Model = new CreateUser { Username = "username" },
        };

        // act
        var result = await handler.Handle(request, TestContext.Current.CancellationToken);

        // assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().BeOfType<ConflictError>();
    }

    [Fact]
    public async Task Handle_OtherUniqueConstraintViolatedOnSave_ExceptionNotHandled()
    {
        // arrange
        Setup();
        var exception = NewUniqueConstraintException([nameof(Domain.Users.User.Id)]);
        _dbContext.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(exception);
        var handler = new CreateUserRequestHandler(logger: _logger, dbContext: _dbContext.Object, validator: _validator);
        var request = new CreateUserRequest
        {
            Model = new CreateUser { Username = "username" },
        };

        // act
        var act = () => handler.Handle(request, TestContext.Current.CancellationToken);

        // assert
        await act.Should().ThrowExactlyAsync<UniqueConstraintException>();
    }

    private static UniqueConstraintException NewUniqueConstraintException(string[]? constraintProperties)
    {
        var exception = new UniqueConstraintException("unique constraint violated");
        // normally populated by the provider specific exception processor which is why the setter is not public
        typeof(UniqueConstraintException).GetProperty(nameof(UniqueConstraintException.ConstraintProperties))!.SetValue(exception, constraintProperties);
        return exception;
    }

    private void Setup(string? usernameSeed = null, Guid? createSequentialGuidResult = null)
    {
        createSequentialGuidResult ??= Guid.CreateSequentialGuid(forSqlServer: false);
        var users = new List<Domain.Users.User>();
        if (usernameSeed != null) users.Add(new Domain.Users.User { Username = usernameSeed });
        _dbContext.Setup(x => x.Users).ReturnsDbSet(users);
        _dbContext.Setup(x => x.CreateSequentialGuid()).Returns(createSequentialGuidResult.Value);
    }
}
