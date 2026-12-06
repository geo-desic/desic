using Desic.Application.Common;
using Desic.Application.Common.Infrastructure;
using Desic.Application.Users;
using Desic.Application.Users.Register;
using Desic.Domain.Common.Extensions;
using Desic.Domain.Common.Interfaces;
using Desic.Domain.Roles;
using Desic.Domain.UserIdentities;
using Desic.Domain.UserRoles;
using Desic.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Infrastructure.Data.UserRoles;

// makes the configured login an administrator, but only while there is no administrator who can sign in; so it creates the first one
// (and can be used to recover when all are lost), but never gives the role back to someone it was deliberately taken from
public sealed class AdministratorSeeder(ApplicationDbContext context, ILogger<AdministratorSeeder> logger, TimeProvider timeProvider)
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<AdministratorSeeder> _logger = logger;
    private readonly TimeProvider _timeProvider = timeProvider;

    private const int LogEventId = LogEvents.SeedAdministrator;

    // returns whether an administrator was added
    public async Task<bool> SeedAsync(SeedApplicationDatabaseAdministratorOptions? options, IReadOnlyMinimalEntity by, CancellationToken cancellationToken = default)
    {
        if (options == null || (string.IsNullOrWhiteSpace(options.Issuer) && string.IsNullOrWhiteSpace(options.Subject) && string.IsNullOrWhiteSpace(options.Username)))
        {
            _logger.LogDebug(LogEventId, "No administrator is configured");
            return false;
        }

        var request = new RegisterUserRequest
        {
            Identity = new ExternalIdentity(Issuer: options.Issuer ?? string.Empty, Subject: options.Subject ?? string.Empty),
            Model = new RegisterUser { Username = options.Username ?? string.Empty },
        };
        // checked even when there already is an administrator, so a mistake isn't discovered only once this is needed
        var validationResult = new RegisterUserRequestValidator().Validate(request); // same rules as registering
        if (!validationResult.IsValid) throw new InvalidOperationException($"The configured administrator is invalid: {validationResult}");

        if (await AdministratorExists(cancellationToken))
        {
            _logger.LogDebug(LogEventId, "Skipping the configured administrator as there already is an administrator");
            return false;
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var userId = await FindUserId(request.Identity, cancellationToken) ?? await AddUser(request, by: by, on: now, cancellationToken: cancellationToken);
        var userRole = new UserRole { Id = _context.CreateSequentialGuid(), RoleId = SystemRoles.Administrator.Id, UserId = userId };
        userRole.SetCreatedAndModifiedBy(by, on: now);
        _context.UserRoles.Add(userRole);
        await _context.SaveChangesAsync(cancellationToken);
        _context.ChangeTracker.Clear(); // no reason to track entities after the changes have been saved

        _logger.LogInformation(LogEventId, "The configured administrator (user {UserId}) was given the {RoleName} role", userId, SystemRoles.Administrator.Name);
        return true;
    }

    // deleted users and roles that were taken away are excluded by the soft delete filter; a user without a linked login can't sign in
    private Task<bool> AdministratorExists(CancellationToken cancellationToken)
        => (from userRole in _context.UserRoles
            join user in _context.Users on userRole.UserId equals user.Id
            where userRole.RoleId == SystemRoles.Administrator.Id && user.IsActive && _context.UserIdentities.Any(x => x.UserId == user.Id)
            select user.Id).AnyAsync(cancellationToken);

    // null when the login is not registered
    private async Task<Guid?> FindUserId(ExternalIdentity identity, CancellationToken cancellationToken)
    {
        var user = await (
            from userIdentity in _context.UserIdentities
            join u in _context.Users on userIdentity.UserId equals u.Id
            where userIdentity.Issuer == identity.Issuer && userIdentity.Subject == identity.Subject
            select new { u.Id, u.IsActive, u.DeletedOn })
            .IgnoreSoftDeleteFilter() // to not treat the login of a deleted user as not registered
            .SingleOrDefaultAsync(cancellationToken);
        if (user != null && (!user.IsActive || user.DeletedOn != null)) throw new InvalidOperationException($"The configured administrator's login belongs to a disabled or deleted user: {user.Id}");
        return user?.Id;
    }

    private async Task<Guid> AddUser(RegisterUserRequest request, IReadOnlyMinimalEntity by, DateTime on, CancellationToken cancellationToken)
    {
        // never use an existing user with this name: it may belong to someone else
        var username = request.Model.Username;
        if (await _context.Users.IgnoreSoftDeleteFilter().AnyAsync(x => x.Username == username, cancellationToken))
        {
            throw new InvalidOperationException($"The configured administrator's username is already used by a user with a different login: {username}");
        }

        var user = new User { Id = _context.CreateSequentialGuid(), IsActive = true, Username = username };
        var identity = new UserIdentity { Id = _context.CreateSequentialGuid(), Issuer = request.Identity.Issuer, Subject = request.Identity.Subject, UserId = user.Id };
        user.SetCreatedAndModifiedBy(by, on: on);
        identity.SetCreatedBy(by, on: on);
        _context.Users.Add(user);
        _context.UserIdentities.Add(identity);
        return user.Id;
    }
}
