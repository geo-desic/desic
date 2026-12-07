using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Access.Get;

public sealed record GetUserAccessRequest : IRequest<GetUserAccessRequest, Task<Result<UserAccessModel>>>
{
    public required Guid UserId { get; init; }
}
