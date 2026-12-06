namespace Desic.Application.Roles.Create;

// permissions are added afterwards, one at a time (see AddRolePermissionRequest)
public sealed record CreateRole
{
    public required string Name { get; init; }
}
