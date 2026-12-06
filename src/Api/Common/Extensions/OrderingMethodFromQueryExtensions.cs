using Desic.Api.Dtos;
using Desic.Application.Common.Models;

namespace Desic.Api.Common.Extensions;

public static class OrderingMethodFromQueryExtensions
{
    public static bool TryConvertToOrderingMethod<T>(this OrderingMethodFromQuery<T> source, out OrderingMethod<T> result) where T : struct, Enum
    {
        if (source.OrderBy.Count == 0 && source.Asc.Count == 0)
        {
            result = OrderingMethod<T>.Default;
            return true;
        }
        // source.OrderBy.Count controls the number of items in the result; more Asc values than OrderBy values is non-sensical, so no conversion is attempted
        if (source.Asc.Count > source.OrderBy.Count)
        {
            result = new();
            return false;
        }
        // any missing Asc values are true (ascending)
        result = new() { OrderBy = [.. source.OrderBy.Select((property, i) => new OrderBy<T> { Ascending = i < source.Asc.Count ? source.Asc[i] : true, Property = property })] };
        return true;
    }
}
