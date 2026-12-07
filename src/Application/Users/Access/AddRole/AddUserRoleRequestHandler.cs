using Desic.Application.Authorization;
using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Interfaces;
using Desic.Application.Roles;
using Desic.Domain.Roles;
using Desic.Domain.UserRoles;
using DispatchR.Abstractions.Send;
using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Users.Access.AddRole;

public sealed class AddUserRoleRequestHandler(ILogger<AddUserRoleRequestHandler> logger, IApplicationDbContext dbContext) : IRequestHandler<AddUserRoleRequest, Task<Result<Success>>>
{
    private readonly ILogger<AddUserRoleRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;

    private const int LogEventId = LogEvents.AddUserRole;

    public async Task<Result<Success>> Handle(AddUserRoleRequest request, CancellationToken cancellationToken)
    {
        if (!await _dbContext.Users.AnyAsync(x => x.Id == request.UserId, cancellationToken)) return UserErrors.NotFound(request.UserId);
        var role = await _dbContext.Roles.GetEntityByIdAsync(id: request.RoleId, cancellationToken: cancellationToken);
        if (role == null) return RoleErrors.NotFound(request.RoleId);

        var cantGrant = role.Id == SystemRoles.Administrator.Id
            ? request.CurrentUser.CheckCanChangeAdministrators()
            : request.CurrentUser.CheckCanGrant((await _dbContext.GetRolePermissionsAsync([role.Id], cancellationToken))[role.Id]);
        if (cantGrant != null) return cantGrant;

        if (await _dbContext.UserRoles.AnyAsync(x => x.UserId == request.UserId && x.RoleId == role.Id, cancellationToken)) return new Success();

        _dbContext.UserRoles.Add(new UserRole { Id = _dbContext.CreateSequentialGuid(), RoleId = role.Id, UserId = request.UserId });
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintException)
        {
            return new Success(); // added by a concurrent request after the check above
        }

        _logger.LogInformation(LogEventId, "Role {RoleId} given to user {UserId}", role.Id, request.UserId);

        return new Success();
    }
}
