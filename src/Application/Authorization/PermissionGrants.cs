using Desic.Application.Users.Current;

namespace Desic.Application.Authorization;

internal static class PermissionGrants
{
    // nobody can give out a permission they don't have (otherwise being allowed to manage access would mean being allowed to do everything)
    internal static PermissionRequiredError? CheckCanGrant(this CurrentUser user, string permission)
        => user.HasPermission(permission) ? null : new PermissionRequiredError($"Only users who have the permission '{permission}' can give it to others");
}
