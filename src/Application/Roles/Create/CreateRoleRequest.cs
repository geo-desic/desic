using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Roles.Create;

public sealed record CreateRoleRequest : IRequest<CreateRoleRequest, Task<Result<CreateRoleResult>>>
{
    public required CreateRole Model { get; init; }
    public bool ReturnRepresentation { get; init; }
}
