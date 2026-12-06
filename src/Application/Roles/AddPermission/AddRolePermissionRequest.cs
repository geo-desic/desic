using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Roles.AddPermission;

// succeeds without changing anything if the role already has the permission
public sealed record AddRolePermissionRequest : IRequest<AddRolePermissionRequest, Task<Result<Success>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required string Permission { get; init; }
    public required Guid RoleId { get; init; }
}
