using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Delete;

// permanent: there is no way to restore a deleted user, unlike a disabled one (see DisableUserRequest)
public sealed record DeleteUserRequest : IRequest<DeleteUserRequest, Task<Result<Success>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required Guid Id { get; init; }
}
