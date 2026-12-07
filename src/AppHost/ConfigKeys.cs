using Desic.Infrastructure.Data.Providers;

namespace Desic.AppHost;

// as environment variable names
public static class ConfigKeys
{
    public static string PasswordInitialization { get; } = ToEnvironmentVariable($"{ApplicationDatabaseConfigKeys.SqlServer.SectionInitializationConnectionBehavior}:Password");
    public static string PasswordMigrations { get; } = ToEnvironmentVariable($"{ApplicationDatabaseConfigKeys.SqlServer.SectionMigrationsConnectionBehavior}:Password");
    public static string PasswordApi { get; } = ToEnvironmentVariable($"{ApplicationDatabaseConfigKeys.SqlServer.SectionApiConnectionBehavior}:Password");

    private static string ToEnvironmentVariable(string key) => key.Replace(":", "__");
}
