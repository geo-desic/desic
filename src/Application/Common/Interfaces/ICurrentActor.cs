using Desic.Domain.Common.Interfaces;

namespace Desic.Application.Common.Interfaces;

// the entity on whose behalf the current unit of work runs (recorded as the "by" in audit values, see AuditingInterceptor);
// currently always the System label, replace the implementation with an authenticated-user aware one once authentication is added
public interface ICurrentActor
{
    IReadOnlyMinimalEntity Actor { get; }
}
