using AwesomeAssertions;
using Desic.Api.Common;
using Desic.Api.Controllers.V1;
using Desic.Application.Common;
using Desic.Application.Users;
using Desic.Application.Users.Create;
using Desic.Application.Users.Get;
using DispatchR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Desic.Api.Tests.Unit.Controllers.V1;

public class UsersControllerTests
{
    private readonly Guid _id = new("00000000-0000-0000-0000-000000000001");
    private readonly ILogger<UsersController> _logger = NullLogger<UsersController>.Instance;
    private readonly Mock<IMediator> _mediator = new();

    [Fact]
    public async Task Get_UserDoesNotExist_Status404NotFound()
    {
        // arrange
        Setup(item: null);
        var controller = NewController();

        // act
        var result = (await controller.Get(_id, cancellationToken: TestContext.Current.CancellationToken))?.Result as ObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(404);
        var problemDetails = result.Value as ProblemDetails;
        problemDetails.Should().NotBeNull();
        problemDetails.Status.Should().Be(404);
    }

    [Fact]
    public async Task Get_UserExists_Status200OK()
    {
        // arrange
        var expectedItem = NewItem();
        Setup(item: expectedItem);
        var controller = NewController();

        // act
        var result = (await controller.Get(_id, cancellationToken: TestContext.Current.CancellationToken))?.Result as OkObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(200);
        result.Value.Should().BeEquivalentTo(expectedItem);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(Headers.Values.PreferRepresentation, true)]
    public async Task Create_Success_Status201WithRelativeLocationAndEntityIdHeader(string? preferHeaderValue, bool expectRepresentation)
    {
        // arrange
        var expectedItem = NewItem(_id);
        var expectedLocation = $"/v1/users/{_id}";
        SetupCreate(new CreateUserResult { Id = _id, Model = expectRepresentation ? expectedItem : null });
        var controller = NewController(location: expectedLocation);

        // act
        var result = (await controller.Create(new CreateUser { Username = "username" }, preferHeaderValue, TestContext.Current.CancellationToken))?.Result as CreatedResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(201);
        result.Location.Should().Be(expectedLocation);
        if (expectRepresentation) result.Value.Should().BeEquivalentTo(expectedItem);
        else result.Value.Should().BeNull();
        controller.HttpContext.Response.Headers[Headers.Keys.EntityId].ToString().Should().Be(_id.ToString());
        _mediator.Verify(x => x.Send(It.Is<CreateUserRequest>(r => r.ReturnRepresentation == expectRepresentation), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task Create_Failure_ProblemWithoutLocationOrEntityIdHeader()
    {
        // arrange
        SetupCreate(new ConflictError("conflict"));
        var controller = NewController(location: "/unexpected");

        // act
        var result = (await controller.Create(new CreateUser { Username = "username" }, null, TestContext.Current.CancellationToken))?.Result as ObjectResult;

        // assert
        result.Should().NotBeNull();
        result.Should().NotBeOfType<CreatedResult>();
        result.StatusCode.Should().Be(409);
        controller.HttpContext.Response.Headers.ContainsKey(Headers.Keys.EntityId).Should().BeFalse();
    }

    private void Setup(UserModel? item)
    {
        var result = item == null ? new Result<UserModel>(new NotFoundError("not found")) : new Result<UserModel>(item);
        _mediator.Setup(x => x.Send(It.IsAny<GetUserByIdRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);
    }

    private void SetupCreate(Result<CreateUserResult> result)
    {
        _mediator.Setup(x => x.Send(It.IsAny<CreateUserRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);
    }

    private UsersController NewController(string? location = null)
    {
        var urlHelper = new Mock<IUrlHelper>();
        urlHelper.Setup(x => x.Action(It.Is<UrlActionContext>(c => c.Action == nameof(UsersController.Get)))).Returns(location);
        return new UsersController(logger: _logger, mediator: _mediator.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            Url = urlHelper.Object,
        };
    }

    private static UserModel NewItem(Guid? id = null)
    {
        id ??= Guid.CreateVersion7();
        return new UserModel
        {
            Id = id.Value,
            Username = "username",
        };
    }
}
