using Desic.Domain.Common.Entities;
using Desic.Domain.Common.Interfaces;
using Desic.Domain.EntityTypes;

namespace Desic.Domain.UserRoles;

// gives a role to a user; a user can have any number of roles
// soft deleted when removed (giving it again adds a new record), so the records are also the history; only records that are not deleted grant access
public class UserRole : SoftDeletableEntity, IStaticEntityType
{
    public static SystemEntityType ClassEntityType => SystemEntityTypes.UserRole;
    public override SystemEntityType SystemEntityType => ClassEntityType;

    public Guid RoleId { get; set; }
    public Guid UserId { get; set; }
}
