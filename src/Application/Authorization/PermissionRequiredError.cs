using Desic.Application.Common;

namespace Desic.Application.Authorization;

// the calling user doesn't have a permission that turned out to be needed while handling the request
// (the permissions always needed by an endpoint are checked before that)
public class PermissionRequiredError(string message) : Error(message)
{
}
