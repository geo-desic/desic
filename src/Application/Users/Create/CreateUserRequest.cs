using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Create;

public sealed record CreateUserRequest : IRequest<CreateUserRequest, Task<Result<CreateUserResult>>>
{
    public required CreateUser Model { get; init; }
    public bool ReturnRepresentation { get; init; }
}
