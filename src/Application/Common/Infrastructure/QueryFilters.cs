using Microsoft.EntityFrameworkCore;

namespace Desic.Application.Common.Infrastructure;

public static class QueryFilters
{
    // named global query filter applied to all soft deletable entities: excludes soft deleted rows from queries by default
    public const string SoftDelete = nameof(SoftDelete);

    public static IQueryable<T> IgnoreSoftDeleteFilter<T>(this IQueryable<T> source) where T : class
        => source.IgnoreQueryFilters([SoftDelete]);
}
