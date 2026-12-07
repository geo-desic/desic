using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Access.AddRole;

// succeeds without changing anything if the user already has the role
public sealed record AddUserRoleRequest : IRequest<AddUserRoleRequest, Task<Result<Success>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required Guid RoleId { get; init; }
    public required Guid UserId { get; init; }
}
