using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Current;

// finds the user linked to a login, fails with UserNotRegisteredError or UserNotActiveError
public sealed record GetCurrentUserRequest : IRequest<GetCurrentUserRequest, Task<Result<CurrentUser>>>
{
    public required ExternalIdentity Identity { get; init; }
}
