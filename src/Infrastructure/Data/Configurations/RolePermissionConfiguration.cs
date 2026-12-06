using Desic.Domain.Authorization;
using Desic.Domain.RolePermissions;
using Desic.Domain.Roles;
using Desic.Infrastructure.Data.Configurations.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Desic.Infrastructure.Data.Configurations;

internal class RolePermissionConfiguration(DatabaseFacade databaseFacade) : IEntityTypeConfiguration<RolePermission>
{
    private readonly DatabaseFacade _databaseFacade = databaseFacade;

    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        var schema = _databaseFacade.SupportsSchemas() ? ApplicationDbContext.AppSchema : null;
        builder.ToTable(nameof(ApplicationDbContext.RolePermissions), schema);
        var columnOrder = builder.ConfigureSoftDeletableEntity(_databaseFacade);
        builder.Property(x => x.RoleId).IsRequired().HasColumnOrder(++columnOrder);
        builder.Property(x => x.Permission).IsRequired().HasMaxLength(Permissions.MaxLength).UseCollation(_databaseFacade.CaseSensitiveCollation()).HasColumnOrder(++columnOrder);
        builder.HasIndex(x => new { x.RoleId, x.Permission }).IsUnique().HasFilter(EntityTypeBuilderExtensions.NotDeletedIndexFilter);
        builder.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.ClientNoAction).IsRequired();
    }
}
