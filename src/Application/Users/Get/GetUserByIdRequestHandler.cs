using Desic.Application.Common;
using Desic.Application.Common.Extensions;
using Desic.Application.Common.Interfaces;
using DispatchR.Abstractions.Send;
using Microsoft.Extensions.Logging;

namespace Desic.Application.Users.Get;

public sealed class GetUserByIdRequestHandler(ILogger<GetUserByIdRequestHandler> logger, IApplicationDbContext dbContext) : IRequestHandler<GetUserByIdRequest, Task<Result<UserModel>>>
{
    private readonly ILogger<GetUserByIdRequestHandler> _logger = logger;
    private readonly IApplicationDbContext _dbContext = dbContext;

    private const int LogEventId = LogEvents.GetUser;

    public async Task<Result<UserModel>> Handle(GetUserByIdRequest request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.GetEntityByIdAsync(id: request.Id, cancellationToken: cancellationToken);
        if (user == null)
        {
            _logger.LogDebug(LogEventId, "User with id {UserId} not found", request.Id);
            return new NotFoundError($"User with id '{request.Id}' was not found");
        }
        return user.ToModel();
    }
}
