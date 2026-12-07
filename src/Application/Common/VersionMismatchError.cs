namespace Desic.Application.Common;

// the item was changed since the caller retrieved it (see Domain.Common.Interfaces.IVersioned)
public class VersionMismatchError() : Error("The item was changed since it was retrieved, retrieve it again before making changes")
{
}
