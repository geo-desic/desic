using Desic.Application.Common;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.Get;

public sealed record GetUserByIdRequest : IRequest<GetUserByIdRequest, Task<Result<UserModel>>>
{
    public required Guid Id { get; init; }
}
