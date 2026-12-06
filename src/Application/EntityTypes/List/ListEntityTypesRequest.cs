using Desic.Application.Common;
using Desic.Application.Common.Models;
using DispatchR.Abstractions.Send;

namespace Desic.Application.EntityTypes.List;

public sealed record ListEntityTypesRequest : IRequest<ListEntityTypesRequest, Task<Result<ListEntityTypesResult>>>
{
    public EntityTypesFilter Filter { get; init; } = new();
    public OrderingMethod<EntityTypesOrderingProperty> OrderingMethod { get; init; } = OrderingMethod<EntityTypesOrderingProperty>.Default;
    public Pagination Pagination { get; init; } = new();
}
