using Desic.Application.Common.Infrastructure;
using Desic.Domain.Roles;

namespace Desic.Application.Roles;

internal sealed class RolesOrderer : EnumQueryableOrderer<RolesOrderingProperty, Role>
{
    public RolesOrderer()
    {
        Map(RolesOrderingProperty.Id, x => x.Id);
        Map(RolesOrderingProperty.Name, x => x.Name);
    }
}
