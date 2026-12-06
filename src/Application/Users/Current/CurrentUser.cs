using Desic.Domain.Common.Interfaces;
using Desic.Domain.EntityTypes;

namespace Desic.Application.Users.Current;

// the registered and active user making the request
public sealed record CurrentUser(Guid Id, string Username) : IReadOnlyMinimalEntity, IReadOnlyNameable
{
    public SystemEntityType SystemEntityType => SystemEntityTypes.User;
    string IReadOnlyNameable.Name => Username;
}
