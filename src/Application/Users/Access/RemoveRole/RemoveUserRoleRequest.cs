using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Access.RemoveRole;

// succeeds without changing anything if the user doesn't have the role
public sealed record RemoveUserRoleRequest : IRequest<RemoveUserRoleRequest, Task<Result<Success>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required Guid RoleId { get; init; }
    public required Guid UserId { get; init; }
}
