using Desic.Api.Common;
using Desic.Application.Users;
using Desic.Application.Users.Get;
using Desic.Application.Users.Register;
using DispatchR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Desic.Api.Controllers.V1;

// the calling user
[Route("v1/[controller]")]
public class MeController(IMediator mediator, IExternalIdentityReader externalIdentityReader, CurrentUserAccessor currentUserAccessor) : ApiControllerBase
{
    private readonly IMediator _mediator = mediator;
    private readonly IExternalIdentityReader _externalIdentityReader = externalIdentityReader;
    private readonly CurrentUserAccessor _currentUserAccessor = currentUserAccessor;

    [HttpGet]
    [ProducesResponseType(typeof(UserModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserModel>> Get(CancellationToken cancellationToken)
    {
        var id = _currentUserAccessor.User!.Id; // set because this action requires a registered user
        var result = await _mediator.Send(new GetUserByIdRequest { Id = id }, cancellationToken);
        return ToActionResult(result);
    }

    // creates a user for the login identified by the access token
    [HttpPost]
    [Authorize(Policy = AuthenticationExtensions.ValidTokenPolicy)] // the caller isn't registered yet
    [ProducesResponseType(typeof(UserModel), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserModel>> Register([FromBody] RegisterUser user, CancellationToken cancellationToken)
    {
        var identity = _externalIdentityReader.Read(User);
        if (identity == null) return Problem(statusCode: StatusCodes.Status403Forbidden, detail: "The access token does not identify a user");

        var result = await _mediator.Send(new RegisterUserRequest { Identity = identity, Model = user }, cancellationToken);
        if (result.IsFailure) return Problem(result.Error);

        var value = result.Value;
        HttpContext.AddResponseHeaderEntityId(value.Id);
        // path-only (relative) Location, see UsersController.Create
        var location = Url.Action(action: nameof(UsersController.Get), controller: "Users", values: new { id = value.Id });
        return Created(location, value);
    }
}
