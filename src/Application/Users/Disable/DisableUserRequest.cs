using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Disable;

// succeeds without changing anything if the user is already disabled
public sealed record DisableUserRequest : IRequest<DisableUserRequest, Task<Result<Success>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required Guid Id { get; init; }
}
