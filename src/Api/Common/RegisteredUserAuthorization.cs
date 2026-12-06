using Desic.Application.Users.Current;
using DispatchR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;

namespace Desic.Api.Common;

// the access token's login must be linked to a user that is neither disabled nor deleted
internal sealed class RegisteredUserRequirement : IAuthorizationRequirement
{
}

internal sealed class RegisteredUserAuthorizationHandler(IMediator mediator, IExternalIdentityReader externalIdentityReader, CurrentUserAccessor currentUserAccessor) : AuthorizationHandler<RegisteredUserRequirement>
{
    private readonly IMediator _mediator = mediator;
    private readonly IExternalIdentityReader _externalIdentityReader = externalIdentityReader;
    private readonly CurrentUserAccessor _currentUserAccessor = currentUserAccessor;

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, RegisteredUserRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true) return; // results in a 401

        var identity = _externalIdentityReader.Read(context.User);
        if (identity == null)
        {
            context.Fail(new ProblemAuthorizationFailureReason(this, "The access token does not identify a user"));
            return;
        }

        var cancellationToken = (context.Resource as HttpContext)?.RequestAborted ?? CancellationToken.None;
        var result = await _mediator.Send(new GetCurrentUserRequest { Identity = identity }, cancellationToken);
        if (result.IsFailure)
        {
            var problemType = result.Error switch
            {
                UserNotRegisteredError => ProblemTypes.UserNotRegistered,
                UserNotActiveError => ProblemTypes.UserNotActive,
                _ => null,
            };
            context.Fail(new ProblemAuthorizationFailureReason(this, result.Error.Message, problemType));
            return;
        }

        _currentUserAccessor.User = result.Value;
        context.Succeed(requirement);
    }
}

// problem type values clients can rely on to tell 403 responses apart
internal static class ProblemTypes
{
    internal const string UserNotActive = "urn:problem-type:user-not-active";
    internal const string UserNotRegistered = "urn:problem-type:user-not-registered"; // the client can register using POST /v1/me
}

internal sealed class ProblemAuthorizationFailureReason(IAuthorizationHandler handler, string message, string? problemType = null) : AuthorizationFailureReason(handler, message)
{
    internal string? ProblemType { get; } = problemType;
}

// writes the reason for a 403 to the response as problem details (the framework's response is empty)
internal sealed class ProblemAuthorizationResultHandler(IProblemDetailsService problemDetailsService) : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();
    private readonly IProblemDetailsService _problemDetailsService = problemDetailsService;

    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        var reason = authorizeResult.Forbidden ? authorizeResult.AuthorizationFailure?.FailureReasons.OfType<ProblemAuthorizationFailureReason>().FirstOrDefault() : null;
        if (reason == null)
        {
            await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
            return;
        }

        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails { Status = StatusCodes.Status403Forbidden, Type = reason.ProblemType, Detail = reason.Message },
        });
    }
}
