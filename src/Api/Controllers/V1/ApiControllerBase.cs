using Desic.Api.Common;
using Desic.Api.Common.Extensions;
using Desic.Api.Dtos;
using Desic.Application.Authorization;
using Desic.Application.Common;
using Desic.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Desic.Api.Controllers.V1;

[ApiController]
// responses any action can return (authentication is required by default, see AuthenticationExtensions); inherited by every action (and so listed in the OpenAPI document)
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class ApiControllerBase : ControllerBase
{
    // success: 200 OK with the value; failure: the matching problem response (see Problem(Error))
    protected ActionResult<T> ToActionResult<T>(Result<T> result) =>
        result.Match<ActionResult<T>>(onSuccess: r => Ok(r), onFailure: e => Problem(e));

    // success: 204 No Content; failure: the matching problem response (see Problem(Error))
    protected ActionResult ToNoContentResult(Result<Success> result) =>
        result.Match<ActionResult>(onSuccess: _ => NoContent(), onFailure: Problem);

    protected ActionResult Problem(Error error)
    {
        if (error is ValidationError v)
        {
            // passed as model state so the framework creates the problem details, as for its own validation errors (which adds the type and trace id)
            var modelState = new ModelStateDictionary(maxAllowedErrors: int.MaxValue);
            foreach (var (key, messages) in v.Failures)
            {
                foreach (var message in messages) modelState.AddModelError(key, message);
            }
            return ValidationProblem(statusCode: StatusCodes.Status400BadRequest, modelStateDictionary: modelState);
        }
        var statusCode = error switch
        {
            ConflictError => StatusCodes.Status409Conflict,
            NotFoundError => StatusCodes.Status404NotFound,
            PermissionRequiredError => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status400BadRequest,
        };
        var type = error is PermissionRequiredError ? ProblemTypes.PermissionRequired : null; // null: the default for the status code
        return Problem(statusCode: statusCode, detail: error.Message, type: type);
    }

    protected OrderingMethod<T>? ConvertOrderingMethod<T>(OrderingMethodFromQuery<T> orderingMethodFromQuery, out ObjectResult? problemResult, ILogger? logger = null, EventId logEventId = default) where T : struct, Enum
    {
        problemResult = null;
        if (!orderingMethodFromQuery.TryConvertToOrderingMethod(out var result))
        {
            const string message = $"{nameof(OrderingMethodFromQuery<>)} is invalid";
            logger?.LogInformation(logEventId, message);
            problemResult = Problem(statusCode: 400, detail: message);
            return null;
        }
        return result;
    }
}
