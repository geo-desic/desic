using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Enable;

// succeeds without changing anything if the user is not disabled
public sealed record EnableUserRequest : IRequest<EnableUserRequest, Task<Result<Success>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required Guid Id { get; init; }
}
