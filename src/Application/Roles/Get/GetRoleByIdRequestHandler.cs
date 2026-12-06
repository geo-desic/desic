using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Interfaces;
using Desic.Domain.Authorization;
using Desic.Domain.Roles;
using DispatchR.Abstractions.Send;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Roles.Get;

public sealed class GetRoleByIdRequestHandler(ILogger<GetRoleByIdRequestHandler> logger, IApplicationDbContext dbContext) : IRequestHandler<GetRoleByIdRequest, Task<Result<RoleModel>>>
{
    private readonly ILogger<GetRoleByIdRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;

    private const int LogEventId = LogEvents.GetRole;

    public async Task<Result<RoleModel>> Handle(GetRoleByIdRequest request, CancellationToken cancellationToken)
    {
        var role = await _dbContext.Roles.GetEntityByIdAsync(id: request.Id, cancellationToken: cancellationToken);
        if (role == null)
        {
            _logger.LogDebug(LogEventId, "Role with id {RoleId} not found", request.Id);
            return RoleErrors.NotFound(request.Id);
        }

        if (role.Id == SystemRoles.Administrator.Id) return new RoleModel(role, Permissions.All); // has no permission records

        var permissions = await _dbContext.RolePermissions.Where(x => x.RoleId == role.Id).Select(x => x.Permission).ToListAsync(cancellationToken);
        return new RoleModel(role, permissions.Where(Permissions.All.Contains)); // ignores permissions that no longer exist
    }
}
