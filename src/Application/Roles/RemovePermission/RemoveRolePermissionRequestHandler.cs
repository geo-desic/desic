using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Interfaces;
using DispatchR.Abstractions.Send;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Roles.RemovePermission;

public sealed class RemoveRolePermissionRequestHandler(ILogger<RemoveRolePermissionRequestHandler> logger, IApplicationDbContext dbContext) : IRequestHandler<RemoveRolePermissionRequest, Task<Result<Success>>>
{
    private readonly ILogger<RemoveRolePermissionRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;

    private const int LogEventId = LogEvents.RemoveRolePermission;

    public async Task<Result<Success>> Handle(RemoveRolePermissionRequest request, CancellationToken cancellationToken)
    {
        var role = await _dbContext.Roles.GetEntityByIdAsync(id: request.RoleId, cancellationToken: cancellationToken);
        if (role == null) return RoleErrors.NotFound(request.RoleId);

        var cantChange = role.CheckCanChange();
        if (cantChange != null) return cantChange;

        var rolePermission = await _dbContext.RolePermissions.SingleOrDefaultAsync(x => x.RoleId == role.Id && x.Permission == request.Permission, cancellationToken);
        if (rolePermission == null) return new Success();

        _dbContext.RolePermissions.Remove(rolePermission); // soft deleted (see AuditingInterceptor in Infrastructure)
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(LogEventId, "Permission {Permission} removed from role {RoleId}", rolePermission.Permission, role.Id);

        return new Success();
    }
}
