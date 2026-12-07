using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Interfaces;
using DispatchR.Abstractions.Send;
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

        var permissions = await _dbContext.GetRolePermissionsAsync([role.Id], cancellationToken);
        return new RoleModel(role, permissions[role.Id]);
    }
}
