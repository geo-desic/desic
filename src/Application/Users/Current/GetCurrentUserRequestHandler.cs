using Desic.Application.Common;
using Desic.Application.Common.Infrastructure;
using Desic.Application.Common.Interfaces;
using DispatchR.Abstractions.Send;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Users.Current;

public sealed class GetCurrentUserRequestHandler(ILogger<GetCurrentUserRequestHandler> logger, IApplicationDbContext dbContext) : IRequestHandler<GetCurrentUserRequest, Task<Result<CurrentUser>>>
{
    private readonly ILogger<GetCurrentUserRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;

    private const int LogEventId = LogEvents.GetCurrentUser;

    public async Task<Result<CurrentUser>> Handle(GetCurrentUserRequest request, CancellationToken cancellationToken)
    {
        // runs for every authenticated request; not cached so that disabling or deleting a user takes effect immediately
        // soft deleted users are included to tell them apart from logins that aren't registered
        var user = await (
            from identity in _dbContext.UserIdentities
            join u in _dbContext.Users on identity.UserId equals u.Id
            where identity.Issuer == request.Identity.Issuer && identity.Subject == request.Identity.Subject
            select new { u.Id, u.Username, u.IsActive, u.DeletedOn })
            .IgnoreSoftDeleteFilter()
            .SingleOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            _logger.LogDebug(LogEventId, "The login is not registered");
            return new UserNotRegisteredError();
        }

        if (!user.IsActive || user.DeletedOn != null)
        {
            _logger.LogInformation(LogEventId, "Access denied for disabled or deleted user {UserId}", user.Id);
            return new UserNotActiveError();
        }

        return new CurrentUser(Id: user.Id, Username: user.Username);
    }
}
