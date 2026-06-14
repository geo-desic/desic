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
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<User>> Get([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        using var loggerScope = _logger.BeginScope($"{nameof(Application.Users.User)}{nameof(Application.Users.User.Id)}:{{{nameof(Application.Users.User)}{nameof(Application.Users.User.Id)}}}", id);
        _logger.LogInformation(LogEvents.GetUser, $"{nameof(UsersController)}.{nameof(Get)}({{{nameof(id)}}})", id);

        var request = new GetUserByIdRequest { Id = id };
        var result = await _mediator.Send(request, cancellationToken);

        return result.Match(onSuccess: r => Ok(r), onFailure: e => Problem(e));
    }

    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<User>> Create([FromBody] CreateUser user, [FromHeader(Name = Headers.Keys.Prefer)] string? preferHeaderValue, CancellationToken cancellationToken)
    {
        using var loggerScope = _logger.BeginScope($"{nameof(CreateUser)}{nameof(CreateUser.Username)}:{{{nameof(CreateUser)}{nameof(CreateUser.Username)}}}", user.Username);
        _logger.LogInformation(LogEvents.CreateUser, $"{nameof(UsersController)}.{nameof(Create)}({nameof(user)}, {{{nameof(preferHeaderValue)}}})", preferHeaderValue);

        var request = new CreateUserRequest { Model = user, ReturnRepresentation = Headers.Values.IsPreferRepresentation(preferHeaderValue) };
        var resultCreate = await _mediator.Send(request, cancellationToken);
        if (resultCreate.IsFailure) return Problem(resultCreate.Error);
        var value = resultCreate.Value;
        _logger.LogDebug(LogEvents.CreateUser, $"Adding '{Headers.Keys.EntityId}' response header with value {{{nameof(Headers.Keys.EntityId)}}}", value.Id);
        HttpContext.AddResponseHeaderEntityId(value.Id);
        if (value.Model != null)
        {
            return CreatedAtAction(nameof(Get), new { id = value.Id }, value.Model);
        }
        return NoContent();
    }
}