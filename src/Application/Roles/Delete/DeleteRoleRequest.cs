using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Roles.Delete;

public sealed record DeleteRoleRequest : IRequest<DeleteRoleRequest, Task<Result<Success>>>
{
    public required Guid Id { get; init; }
}
