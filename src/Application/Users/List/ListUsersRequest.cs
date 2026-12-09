using Desic.Application.Common;
using Desic.Application.Common.Models;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Users.List;

public sealed record ListUsersRequest : IRequest<ListUsersRequest, Task<Result<ListUsersResult>>>
{
    public UsersFilter Filter { get; init; } = new();
    public OrderingMethod<UsersOrderingProperty> OrderingMethod { get; init; } = OrderingMethod<UsersOrderingProperty>.Default;
    public Pagination Pagination { get; init; } = new();
}
