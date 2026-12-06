using Desic.Application.Common;
using Desic.Application.Common.Models;
using DispatchR.Abstractions.Send;

namespace Desic.Application.Iso3166Countries.List;

public sealed record ListIso3166CountriesRequest : IRequest<ListIso3166CountriesRequest, Task<Result<ListIso3166CountriesResult>>>
{
    public Iso3166CountriesFilter Filter { get; init; } = new();
    public OrderingMethod<Iso3166CountriesOrderingProperty> OrderingMethod { get; init; } = OrderingMethod<Iso3166CountriesOrderingProperty>.Default;
    public Pagination Pagination { get; init; } = new();
}
