using Desic.Application.Common.Interfaces;
using Desic.Application.Users.Current;
using Desic.Domain.Common.Interfaces;
using Desic.Domain.Labels;

namespace Desic.Api.Common;

// holds the user making the request (scoped), set by RegisteredUserAuthorizationHandler
// must not depend on the DbContext because the DbContext depends on it (through the AuditingInterceptor)
public sealed class CurrentUserAccessor : ICurrentActor
{
    // null outside of requests that require a registered user (e.g. background services, anonymous endpoints)
    public CurrentUser? User { get; set; }

    public IReadOnlyMinimalEntity Actor => User is { } user ? user : SystemLabels.System;
}
