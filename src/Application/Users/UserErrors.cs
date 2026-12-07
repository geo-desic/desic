using Desic.Application.Common;
using Desic.Domain.Users;
using EntityFramework.Exceptions.Common;

namespace Desic.Application.Users;

internal static class UserErrors
{
    internal static NotFoundError NotFound(Guid id) => new($"User with id '{id}' was not found");

    internal static ConflictError UsernameExists(string username) => new($"A user with username '{username}' already exists");

    // for exceptions thrown when only a user is saved
    // the violated constraint's properties are only identified by some providers (e.g. SqlServer, not Sqlite); when unidentified
    // the violation is assumed to be the username since it is the only unique constraint on users other than the (generated) id
    internal static bool IsUsernameViolation(this UniqueConstraintException ex)
        => ex.ConstraintProperties is null || ex.ConstraintProperties.Contains(nameof(User.Username));
}
