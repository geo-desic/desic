using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Access.AddPermission;

// gives the permission directly, regardless of the user's roles; succeeds without changing anything if that was already done
public sealed record AddUserPermissionRequest : IRequest<AddUserPermissionRequest, Task<Result<Success>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required string Permission { get; init; }
    public required Guid UserId { get; init; }
}
