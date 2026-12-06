using Desic.Application.Common.Models;
using Desic.Domain.Roles;
using System.Diagnostics.CodeAnalysis;

namespace Desic.Application.Roles;

public class RoleModel : SoftDeletableModel
{
    public RoleModel() : base() { }

    [SetsRequiredMembers]
    public RoleModel(Role role, IEnumerable<string> permissions) : base(role)
    {
        Name = role.Name;
        Permissions = [.. permissions.Order(StringComparer.Ordinal)];
    }

    public required string Name { get; set; }
    public required IReadOnlyList<string> Permissions { get; set; }
}
