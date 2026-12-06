using Desic.Api.Common.Extensions;
using Desic.Api.Dtos;
using Desic.Application.Common;
using Desic.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace Desic.Api.Controllers.V1;

[ApiController]
//[RequiredScope(RequiredScopesConfigurationKey = "AzureAd:Scopes")]
// responses any action can return once authentication is enabled; inherited by every action (and so listed in the OpenAPI document)
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class ApiControllerBase : ControllerBase
{
    // success: 200 OK with the value; failure: the matching problem response (see Problem(Error))
    protected ActionResult<T> ToActionResult<T>(Result<T> result) =>
        result.Match<ActionResult<T>>(onSuccess: r => Ok(r), onFailure: e => Problem(e));

    protected ActionResult Problem(Error error)
    {
        if (error is ValidationError v)
        {
            var details = new ValidationProblemDetails(v.Failures);
            return ValidationProblem(details);
        }
        var statusCode = error switch
        {
            ConflictError => StatusCodes.Status409Conflict,
            NotFoundError => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status400BadRequest,
        };
        return Problem(statusCode: statusCode, detail: error.Message);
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
