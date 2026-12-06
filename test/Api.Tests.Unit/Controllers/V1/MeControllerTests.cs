using AwesomeAssertions;
using Desic.Api.Common;
using Desic.Api.Controllers.V1;
using Desic.Application.Common;
using Desic.Application.Users;
using Desic.Application.Users.Register;
using DispatchR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using System.Security.Claims;

namespace Desic.Api.Tests.Unit.Controllers.V1;

public class MeControllerTests
{
    private const string Location = "/location";
    private static readonly ExternalIdentity _identity = new(Issuer: "issuer", Subject: "subject");
    private readonly Mock<IMediator> _mediator = new();

    [Fact]
    public async Task Register_Success_Status201WithUserAndHeaders()
    {
        // arrange
        var expected = new UserModel { Id = Guid.CreateVersion7(), Username = "username" };
        Setup(expected);
        var controller = NewController(_identity);

        // act
        var result = (await Register(controller)).Result as CreatedResult;

        // assert
        result.Should().NotBeNull();
        result.Location.Should().Be(Location);
        result.Value.Should().Be(expected);
        controller.HttpContext.Response.Headers[Headers.Keys.EntityId].ToString().Should().Be(expected.Id.ToString());
        _mediator.Verify(x => x.Send(It.Is<RegisterUserRequest>(r => r.Identity == _identity), It.IsAny<CancellationToken>()), Times.Once());
    }

    [Fact]
    public async Task Register_Failure_Status409()
    {
        // arrange
        Setup(new ConflictError("conflict"));

        // act
        var result = (await Register(NewController(_identity))).Result as ObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(409);
    }

    [Fact]
    public async Task Register_TokenDoesNotIdentifyLogin_Status403AndRequestNotSent()
    {
        // act
        var result = (await Register(NewController(identity: null))).Result as ObjectResult;

        // assert
        result.Should().NotBeNull();
        result.StatusCode.Should().Be(403);
        _mediator.VerifyNoOtherCalls();
    }

    private static Task<ActionResult<UserModel>> Register(MeController controller) => controller.Register(new RegisterUser { Username = "username" }, TestContext.Current.CancellationToken);

    private void Setup(Result<UserModel> result) => _mediator.Setup(x => x.Send(It.IsAny<RegisterUserRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);

    private MeController NewController(ExternalIdentity? identity)
    {
        var reader = new Mock<IExternalIdentityReader>();
        reader.Setup(x => x.Read(It.IsAny<ClaimsPrincipal>())).Returns(identity);
        var urlHelper = new Mock<IUrlHelper>();
        urlHelper.Setup(x => x.Action(It.IsAny<UrlActionContext>())).Returns(Location);
        return new MeController(mediator: _mediator.Object, externalIdentityReader: reader.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
            Url = urlHelper.Object,
        };
    }
}
