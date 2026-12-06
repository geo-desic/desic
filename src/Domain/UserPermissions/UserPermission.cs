using Desic.Domain.Common.Entities;
using Desic.Domain.Common.Interfaces;
using Desic.Domain.EntityTypes;

namespace Desic.Domain.UserPermissions;

// a permission given directly to a user, in addition to the ones from their roles
// soft deleted when removed (giving it again adds a new record), so the records are also the history; only records that are not deleted grant access
public class UserPermission : SoftDeletableEntity, IStaticEntityType
{
    public static SystemEntityType ClassEntityType => SystemEntityTypes.UserPermission;
    public override SystemEntityType SystemEntityType => ClassEntityType;

    public required string Permission { get; set; } // one of Authorization.Permissions
    public Guid UserId { get; set; }
}
