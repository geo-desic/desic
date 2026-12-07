using Desic.Application.Common;
using Desic.Application.Common.Interfaces;
using DispatchR.Abstractions.Send;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Users.Access.RemovePermission;

public sealed class RemoveUserPermissionRequestHandler(ILogger<RemoveUserPermissionRequestHandler> logger, IApplicationDbContext dbContext) : IRequestHandler<RemoveUserPermissionRequest, Task<Result<Success>>>
{
    private readonly ILogger<RemoveUserPermissionRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;

    private const int LogEventId = LogEvents.RemoveUserPermission;

    public async Task<Result<Success>> Handle(RemoveUserPermissionRequest request, CancellationToken cancellationToken)
    {
        if (!await _dbContext.Users.AnyAsync(x => x.Id == request.UserId, cancellationToken)) return UserErrors.NotFound(request.UserId);

        var userPermission = await _dbContext.UserPermissions.SingleOrDefaultAsync(x => x.UserId == request.UserId && x.Permission == request.Permission, cancellationToken);
        if (userPermission == null) return new Success();

        _dbContext.UserPermissions.Remove(userPermission); // soft deleted (see AuditingInterceptor in Infrastructure)
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(LogEventId, "Permission {Permission} taken away from user {UserId}", userPermission.Permission, request.UserId);

        return new Success();
    }
}
