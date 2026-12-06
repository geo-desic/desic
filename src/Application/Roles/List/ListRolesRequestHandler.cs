using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Infrastructure;
using Desic.Application.Common.Interfaces;
using DispatchR.Abstractions.Send;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Roles.List;

public sealed class ListRolesRequestHandler(ILogger<ListRolesRequestHandler> logger, IApplicationDbContext dbContext) : IRequestHandler<ListRolesRequest, Task<Result<ListRolesResult>>>
{
    private readonly ILogger<ListRolesRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;
    internal const bool IncludeTotalCountAllowed = true;
    private const int LogEventId = LogEvents.ListRoles;
    internal const int MaximumAllowedCount = 100;

    public async Task<Result<ListRolesResult>> Handle(ListRolesRequest request, CancellationToken cancellationToken)
    {
        var pagination = request.Pagination.Sanitize(settings: GetRequestSanitizationSettings());

        var query = _dbContext.Roles.ApplyFilter(filter: request.Filter).OrderBy(orderingMethod: request.OrderingMethod).SelectToView();
        return await query.ToListResultAsync<RoleView, ListRolesResult>(pagination: pagination, cancellationToken: cancellationToken);
    }

    private PaginationSanitizationSettings GetRequestSanitizationSettings() =>
        new()
        {
            IncludeTotalCountAllowed = IncludeTotalCountAllowed,
            MaximumAllowedCount = MaximumAllowedCount,
            Logger = _logger,
            LogEventId = LogEventId
        };
}
