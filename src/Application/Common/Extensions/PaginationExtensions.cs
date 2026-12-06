using Desic.Application.Common.Interfaces;
using Desic.Application.Common.Models;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Common.Extensions;

internal static class PaginationExtensions
{
    // returns a sanitized copy; the (bound) source is left unchanged
    public static Pagination Sanitize(this Pagination source, IPaginationSanitizationSettings settings)
    {
        var result = source;
        if (result.Count < 0)
        {
            settings.Logger?.LogWarning(settings.LogEventId, $"Negative {nameof(IPagination.Count)} is not supported, defaulting to 0");
            result = result with { Count = 0 };
        }
        if (result.Count > settings.MaximumAllowedCount)
        {
            settings.Logger?.LogInformation(settings.LogEventId, "Requested count is greater than maximum allowed, capping at the maximum: {RequestCount} > {MaximumAllowedCount}", result.Count, settings.MaximumAllowedCount);
            result = result with { Count = settings.MaximumAllowedCount };
        }
        if (result.StartIndex < 0)
        {
            settings.Logger?.LogWarning(settings.LogEventId, $"Negative {nameof(IPagination.StartIndex)} is not supported, defaulting to 0");
            result = result with { StartIndex = 0 };
        }
        if (!settings.IncludeTotalCountAllowed && result.IncludeTotalCount)
        {
            settings.Logger?.LogInformation(settings.LogEventId, "Including total count is not allowed for this type of request, switching to false");
            result = result with { IncludeTotalCount = false };
        }
        return result;
    }
}
