using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Roles.Get;

public sealed record GetRoleByIdRequest : IRequest<GetRoleByIdRequest, Task<Result<RoleModel>>>
{
    public required Guid Id { get; init; }
}
