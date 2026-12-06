using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Desic.Infrastructure.Data;

internal static class DatabaseFacadeExtensions
{
    // for columns that must be compared exactly; null: the provider's default is used (already case-sensitive for e.g. sqlite and postgresql)
    internal static string? CaseSensitiveCollation(this DatabaseFacade source)
    {
        return source.ProviderName switch
        {
            ProviderNames.MySql => "utf8mb4_bin",
            ProviderNames.MySqlPomelo => "utf8mb4_bin",
            ProviderNames.SqlServer => "Latin1_General_100_BIN2",
            _ => null,
        };
    }

    internal static string DateTimeUtc(this DatabaseFacade source)
    {
        return source.ProviderName switch
        {
            ProviderNames.Cosmos => "GetCurrentDateTime()",
            ProviderNames.MySql => "UTC_TIMESTAMP()",
            ProviderNames.MySqlPomelo => "UTC_TIMESTAMP()",
            ProviderNames.Oracle => "CAST(SYS_EXTRACT_UTC(SYSTIMESTAMP) AS DATE)",
            ProviderNames.PostgreSQL => "now() at time zone 'utc'",
            ProviderNames.Sqlite => "DATETIME('now')",
            ProviderNames.SqlServer => "SYSUTCDATETIME()",
            _ => "SYSUTCDATETIME()",
        };
    }

    private static bool IsSqlite(this DatabaseFacade source) => source.ProviderName == ProviderNames.Sqlite;

    internal static bool IsSqlServer(this DatabaseFacade source) => source.ProviderName == ProviderNames.SqlServer;

    internal static bool SupportsSchemas(this DatabaseFacade source) => !source.IsSqlite();

    internal static string ToDelimitedIdentifier(this DatabaseFacade source, string identifier)
    {
        return source.ProviderName switch
        {
            ProviderNames.Cosmos => $"[{identifier}]",
            ProviderNames.MySql => $"`{identifier}`",
            ProviderNames.MySqlPomelo => $"`{identifier}`",
            ProviderNames.Oracle => $"\"{identifier}\"",
            ProviderNames.PostgreSQL => $"\"{identifier}\"",
            ProviderNames.Sqlite => $"\"{identifier}\"",
            ProviderNames.SqlServer => $"[{identifier}]",
            _ => $"[{identifier}]",
        };
    }
}
