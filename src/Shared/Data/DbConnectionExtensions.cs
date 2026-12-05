using System.Data.Common;

namespace Desic.Shared.Data;

public static class DbConnectionExtensions
{
    public static async Task<bool> TryOpenAsync(this DbConnection connection, CancellationToken cancellationToken = default)
    {
        try
        {
            await connection.OpenAsync(cancellationToken);
            return true;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            // a failure to connect is reported via the return value; cancellation is propagated to the caller
            return false;
        }
    }
}
