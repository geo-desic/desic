using Desic.Api.Common;
using Desic.Application.Common;
using Desic.Application.Users;
using Desic.Application.Users.Create;
using Desic.Application.Users.Get;
using DispatchR;
using Microsoft.AspNetCore.Mvc;

namespace Desic.Api.Controllers.V1;

[Route("v1/[controller]")]
public class UsersController(ILogger<UsersController> logger, IMediator mediator) : ApiControllerBase
{
    private readonly ILogger<UsersController> _logger = logger;
    private readonly IMediator _mediator = mediator;

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserModel), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserModel>> Get([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        using var loggerScope = _logger.BeginScope("UserId:{UserId}", id);
        _logger.LogInformation(LogEvents.GetUser, $"{nameof(UsersController)}.{nameof(Get)}({{{nameof(id)}}})", id);

        var request = new GetUserByIdRequest { Id = id };
        var result = await _mediator.Send(request, cancellationToken);

        return result.Match(onSuccess: r => Ok(r), onFailure: e => Problem(e));
    }

    [HttpPost]
    [ProducesResponseType(typeof(UserModel), StatusCodes.Status201Created)] // body only with "Prefer: return=representation"
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserModel>> Create([FromBody] CreateUser user, [FromHeader(Name = Headers.Keys.Prefer)] string? preferHeaderValue, CancellationToken cancellationToken)
    {
        using var loggerScope = _logger.BeginScope($"{nameof(CreateUser)}{nameof(CreateUser.Username)}:{{{nameof(CreateUser)}{nameof(CreateUser.Username)}}}", user.Username);
        _logger.LogInformation(LogEvents.CreateUser, $"{nameof(UsersController)}.{nameof(Create)}({nameof(user)}, {{{nameof(preferHeaderValue)}}})", preferHeaderValue);

        var request = new CreateUserRequest { Model = user, ReturnRepresentation = Headers.Values.IsPreferRepresentation(preferHeaderValue) };
        var resultCreate = await _mediator.Send(request, cancellationToken);
        if (resultCreate.IsFailure) return Problem(resultCreate.Error);
        var value = resultCreate.Value;
        _logger.LogDebug(LogEvents.CreateUser, $"Adding '{Headers.Keys.EntityId}' response header with value {{{nameof(Headers.Keys.EntityId)}}}", value.Id);
        HttpContext.AddResponseHeaderEntityId(value.Id);
        // 201 with a path-only (relative) Location (e.g. /v1/Users/{id}), resolved by the client against the request uri, so the api
        // never needs to know its public scheme/host (which differ behind tls terminating proxies, ingresses and gateways);
        // the body is only included when requested ("Prefer: return=representation"), otherwise it is empty
        var location = Url.Action(nameof(Get), new { id = value.Id });
        return Created(location, value.Model);
    }
}