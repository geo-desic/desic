using Desic.Application.Common.Interfaces;

namespace Desic.Application.Common.Models;

public sealed record OrderingMethod<T> : IOrderingMethod<T> where T : struct, Enum
{
    public IReadOnlyList<OrderBy<T>> OrderBy { get; init; } = [];
    IReadOnlyList<IOrderBy<T>> IOrderingMethod<T>.OrderBy => OrderBy;

    public static OrderingMethod<T> Default => new() { OrderBy = [new OrderBy<T> { Property = default, Ascending = true }] };
}
