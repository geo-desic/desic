using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Register;

// creates a user for the caller and links the caller's login to it
public sealed record RegisterUserRequest : IRequest<RegisterUserRequest, Task<Result<UserModel>>>
{
    public required ExternalIdentity Identity { get; init; }
    public required RegisterUser Model { get; init; }
}
