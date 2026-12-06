using Desic.Application.Common;

namespace Desic.Application.Users.Current;

// no user is linked to the login
public sealed class UserNotRegisteredError() : Error("This login is not registered")
{
}

// the linked user is disabled or deleted (deliberately not specified which)
public sealed class UserNotActiveError() : Error("This user does not have access")
{
}
