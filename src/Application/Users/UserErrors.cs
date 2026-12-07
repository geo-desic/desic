using Desic.Application.Common;

namespace Desic.Application.Users;

internal static class UserErrors
{
    internal static NotFoundError NotFound(Guid id) => new($"User with id '{id}' was not found");
}
