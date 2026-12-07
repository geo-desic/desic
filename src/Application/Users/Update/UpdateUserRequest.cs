using Desic.Application.Common;
using Desic.Application.Users.Current;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Update;

public sealed record UpdateUserRequest : IRequest<UpdateUserRequest, Task<Result<UserModel>>>
{
    public required CurrentUser CurrentUser { get; init; }
    public required Guid Id { get; init; }
    public required UpdateUser Model { get; init; }
    public required Guid Version { get; init; } // of the user the changes are based on (UserModel.Version)
}
