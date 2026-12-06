using Desic.Domain.EntityTypes;
using Desic.Domain.Iso3166Countries;
using Desic.Domain.Labels;
using Desic.Domain.Processes;
using Desic.Domain.RolePermissions;
using Desic.Domain.Roles;
using Desic.Domain.Tags;
using Desic.Domain.UserIdentities;
using Desic.Domain.UserPermissions;
using Desic.Domain.UserRoles;
using Desic.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Desic.Application.Common.Interfaces;

public interface IApplicationDbContext : IBaseDbContext
{
    Guid CreateSequentialGuid();

    // alphabetized dbsets
    DbSet<EntityType> EntityTypes { get; }
    DbSet<Iso3166Country> Iso3166Countries { get; }
    DbSet<Label> Labels { get; }
    DbSet<Process> Processes { get; }
    DbSet<RolePermission> RolePermissions { get; }
    DbSet<Role> Roles { get; }
    DbSet<Tag> Tags { get; }
    DbSet<UserIdentity> UserIdentities { get; }
    DbSet<UserPermission> UserPermissions { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<User> Users { get; }
}
