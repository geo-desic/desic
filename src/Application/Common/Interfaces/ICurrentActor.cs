using Desic.Domain.Common.Interfaces;

namespace Desic.Application.Common.Interfaces;

// the entity on whose behalf the current unit of work runs (recorded as the "by" in audit values, see AuditingInterceptor);
// the calling user in the Api (see CurrentUserAccessor), the System label elsewhere
public interface ICurrentActor
{
    IReadOnlyMinimalEntity Actor { get; }
}
