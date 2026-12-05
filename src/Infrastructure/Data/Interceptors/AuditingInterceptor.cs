using Desic.Application.Common.Interfaces;
using Desic.Domain.Common.Extensions;
using Desic.Domain.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Desic.Infrastructure.Data.Interceptors;

// fills in the created/modified audit values (by the current actor, on the current time) when changes are saved, so use cases don't have to;
// values that were set explicitly in the unit of work (e.g. seeding as a process, test data with fixed dates) are left as they are:
// - added entities: created/modified are filled only while their "on" value is still unset (default)
// - modified entities: modified is filled only if its "on" value was not changed explicitly
// note: bulk operations (ExecuteUpdate/ExecuteDelete) bypass the change tracker and therefore this interceptor
internal sealed class AuditingInterceptor(ICurrentActor currentActor, TimeProvider timeProvider) : SaveChangesInterceptor
{
    private readonly ICurrentActor _currentActor = currentActor;
    private readonly TimeProvider _timeProvider = timeProvider;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAuditValues(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ApplyAuditValues(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAuditValues(DbContext? context)
    {
        if (context is null) return;
        var by = _currentActor.Actor;
        var on = _timeProvider.GetUtcNow().UtcDateTime; // the same value for every entity in the unit of work
        foreach (var entry in context.ChangeTracker.Entries()) // detects changes first, so IsModified below is accurate
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity is ICreatable creatable && creatable.CreatedOn == default) creatable.SetCreatedBy(by, on);
                    if (entry.Entity is IModifiable addedModifiable && addedModifiable.ModifiedOn == default) addedModifiable.SetModifiedBy(by, on);
                    break;
                case EntityState.Modified:
                    if (entry.Entity is IModifiable modifiable && !entry.Property(nameof(IModifiable.ModifiedOn)).IsModified) modifiable.SetModifiedBy(by, on);
                    break;
            }
        }
    }
}
