namespace Desic.Domain.Common.Interfaces;

// for entities that need protection against lost updates (someone saving an edit based on outdated values, undoing a change made in the meantime)
// the version changes whenever the entity is saved (see AuditingInterceptor in Infrastructure), and saving fails if it was changed by someone else since it was loaded
public interface IVersioned
{
    Guid Version { get; set; }
}
