using Desic.Domain.Common.Entities;
using Desic.Domain.Common.Interfaces;
using Desic.Domain.EntityTypes;

namespace Desic.Domain.RolePermissions;

// a permission that everyone with the role has
// soft deleted when removed (giving it again adds a new record), so the records are also the history; only records that are not deleted grant access
public class RolePermission : SoftDeletableEntity, IStaticEntityType
{
    public static SystemEntityType ClassEntityType => SystemEntityTypes.RolePermission;
    public override SystemEntityType SystemEntityType => ClassEntityType;

    public required string Permission { get; set; } // one of Authorization.Permissions
    public Guid RoleId { get; set; }
}
