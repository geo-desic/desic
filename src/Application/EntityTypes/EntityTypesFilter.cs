using Desic.Application.Common.Infrastructure;
using Desic.Application.Common.Models;
using System.ComponentModel;

namespace Desic.Application.EntityTypes;

public sealed record EntityTypesFilter : Filter
{
    [Description(Filters.DescriptionNonNullExact)]
    public string? Key { get; init; }

    [Description(Filters.DescriptionNonNullExact)]
    public string? Name { get; init; }
}
