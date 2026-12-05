using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Infrastructure;
using Desic.Application.Common.Interfaces;
using Desic.Domain.Common.Extensions;
using Desic.Domain.Labels;
using DispatchR.Abstractions.Send;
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
            _logger.LogDebug(LogEventId, "A user with username '{Username}' already exists", request.Model.Username);
            return new ConflictError($"A user with username '{request.Model.Username}' already exists");
        }

        var user = new Domain.Users.User
        {
            Id = _dbContext.CreateSequentialGuid(),
            IsActive = true,
            Username = request.Model.Username!
        };

        user.SetCreatedAndModifiedBy(by: SystemLabels.System, on: DateTime.UtcNow);

        _dbContext.Users.Add(user);

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogDebug(LogEventId, "User was successfully persisted with id = {UserId}", user.Id);

        var result = new CreateUserResult { Id = user.Id };

        if (!request.ReturnRepresentation) return result;

        result.Model = user.ToModel();

        return result;
    }
}
