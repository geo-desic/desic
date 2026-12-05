using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Infrastructure;
using Desic.Application.Common.Interfaces;
using Desic.Domain.Common.Extensions;
using Desic.Domain.Labels;
using DispatchR.Abstractions.Send;
using EntityFramework.Exceptions.Common;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Users.Create;

public sealed class CreateUserRequestHandler(ILogger<CreateUserRequestHandler> logger, IApplicationDbContext dbContext, IValidator<CreateUser> validator) : IRequestHandler<CreateUserRequest, Task<Result<CreateUserResult>>>
{
    private readonly ILogger<CreateUserRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;
    private readonly IValidator<CreateUser> _validator = validator;

    private const int LogEventId = LogEvents.CreateUser;

    public async Task<Result<CreateUserResult>> Handle(CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (!_validator.InstanceIsValid(request.Model, out var error)) return error!;

        // soft deleted users are included because usernames remain reserved after deletion (and are covered by the unique index)
        if (await _dbContext.Users.IgnoreSoftDeleteFilter().AnyAsync(x => x.Username == request.Model.Username, cancellationToken))
        {
            return UsernameConflict(request.Model.Username);
        }

        var user = new Domain.Users.User
        {
            Id = _dbContext.CreateSequentialGuid(),
            IsActive = true,
            Username = request.Model.Username!
        };

        user.SetCreatedAndModifiedBy(by: SystemLabels.System, on: DateTime.UtcNow);

        _dbContext.Users.Add(user);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (UniqueConstraintException ex) when (IsUsernameUniqueConstraintViolation(ex))
        {
            // a concurrent request created a user with the same username after the check above
            return UsernameConflict(request.Model.Username);
        }

        _logger.LogDebug(LogEventId, "User was successfully persisted with id = {UserId}", user.Id);

        var result = new CreateUserResult { Id = user.Id };

        if (!request.ReturnRepresentation) return result;

        result.Model = user.ToModel();

        return result;
    }

    // the violated constraint's properties are only identified by some providers (e.g. SqlServer, not Sqlite); when unidentified
    // the violation is assumed to be the username since it is the only unique constraint on users other than the (generated) id
    private static bool IsUsernameUniqueConstraintViolation(UniqueConstraintException ex)
        => ex.ConstraintProperties is null || ex.ConstraintProperties.Contains(nameof(Domain.Users.User.Username));

    private ConflictError UsernameConflict(string username)
    {
        _logger.LogDebug(LogEventId, "A user with username '{Username}' already exists", username);
        return new ConflictError($"A user with username '{username}' already exists");
    }
}
