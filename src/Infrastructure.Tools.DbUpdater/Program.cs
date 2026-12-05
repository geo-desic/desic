using Desic.Domain;
using Desic.Infrastructure;
using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.Sqlite;
using Desic.Infrastructure.Data.SqlServer;
using Desic.Infrastructure.Tools.DbUpdater;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder();
var config = builder.Configuration;
// the provider appsettings files are copied to the output directory (not the project directory), so resolve them from the app base directory
// rather than the content root (current directory), which differs depending on how the app is launched (e.g. aspire, dotnet run, visual studio)
var appBaseDirectoryFileProvider = new PhysicalFileProvider(AppContext.BaseDirectory);
config.Sources.Insert(0, new JsonConfigurationSource() { FileProvider = appBaseDirectoryFileProvider, Path = "sqlserver.appsettings.json", Optional = true });
config.Sources.Insert(0, new JsonConfigurationSource() { FileProvider = appBaseDirectoryFileProvider, Path = "sqlite.appsettings.json", Optional = true });
var mappings = new Dictionary<string, string>
{
    { "-c", Desic.Infrastructure.Tools.DbUpdater.ConfigKeys.ConnectionStringMigrations },
    { "-ci", Desic.Infrastructure.Tools.DbUpdater.ConfigKeys.ConnectionStringInitialization },
    { "-p", Desic.Infrastructure.Tools.DbUpdater.ConfigKeys.DbProvider },
    { "--provider", Desic.Infrastructure.Tools.DbUpdater.ConfigKeys.DbProvider },
};
config.AddCommandLine(args, mappings);

var dbProvider = config.GetValue<string>(Desic.Infrastructure.Tools.DbUpdater.ConfigKeys.DbProvider) ?? throw new InvalidOperationException("Database provider could not be determined");

builder.Services.AddDomain().AddInfrastructure();
builder.Services.AddHostedService<WorkerService>();

var connectionStringMigrations = config.GetConnectionStringMigrations();

switch (dbProvider)
{
    case DbProviders.Sqlite:
        builder.Services.AddSqliteInfrastructure(config: config, connectionString: connectionStringMigrations);
        break;
    case DbProviders.SqlServer:
        builder.Services.AddSqlServerInfrastructure(config: config, connectionString: connectionStringMigrations);
        break;
    default:
        throw new NotSupportedException($"Unsupported database provider: {dbProvider}");
}

using IHost host = builder.Build();

await host.RunAsync();