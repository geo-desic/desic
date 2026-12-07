using Desic.Domain.Common.Interfaces;
using Desic.Domain.EntityTypes;

namespace Desic.Application.Users.Current;

// the registered and active user making the request, with the permissions from their roles and the ones given to them directly
public sealed record CurrentUser(Guid Id, string Username, IReadOnlySet<string> Permissions) : IReadOnlyMinimalEntity, IReadOnlyNameable
{
    // only for rules about administrators themselves, everything else should check permissions
    public bool IsAdministrator { get; init; }

    public SystemEntityType SystemEntityType => SystemEntityTypes.User;
    string IReadOnlyNameable.Name => Username;

    // all permission checks should use this (permission: one of Domain.Authorization.Permissions)
    public bool HasPermission(string permission) => Permissions.Contains(permission);
}
