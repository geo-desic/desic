using Desic.Application.Common.Interfaces;
using Desic.Domain.Roles;

namespace Desic.Application.Authorization;

public static class AdministratorQueries
{
    // the users who can actually act as an administrator: deleted users and roles that were taken away are excluded by the soft delete filter,
    // and disabled users or users without a linked login can't sign in
    public static IQueryable<Guid> QueryAdministratorUserIds(this IApplicationDbContext dbContext)
        => from userRole in dbContext.UserRoles
           join user in dbContext.Users on userRole.UserId equals user.Id
           where userRole.RoleId == SystemRoles.Administrator.Id && user.IsActive && dbContext.UserIdentities.Any(x => x.UserId == user.Id)
           select user.Id;
}
