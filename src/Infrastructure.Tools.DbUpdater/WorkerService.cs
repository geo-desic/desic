using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.SqlServer;
using DispatchR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Desic.Infrastructure.Tools.DbUpdater;

public class WorkerService(IConfiguration config, IHostApplicationLifetime hostApplicationLifetime, ILogger<WorkerService> logger, IServiceProvider serviceProvider) : BackgroundService
{
    private readonly IConfiguration _config = config;
    private int? _exitCode;
    private readonly IHostApplicationLifetime _hostApplicationLifetime = hostApplicationLifetime;
    private readonly ILogger<WorkerService> _logger = logger;
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    private const string MigrationsConnectionStringSentinel = "migrations";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var initializationPerformed = false;
        var migrationsPerformed = false;

        var dbProvider = _config.GetValue<string>(ConfigKeys.DbProvider);
        if (dbProvider == null)
        {
            _logger.LogError("Database provider could not be determined");
            StopApplication(exitCode: 1);
            return;
        }

        // initialization
        if (_config.InitializationEnabled())
        {
            var connectionStringInitialization = _config.GetConnectionStringInitialization();
            initializationPerformed = await PerformInitialization(dbProvider: dbProvider, connectionString: connectionStringInitialization, cancellationToken: stoppingToken);
        }
        else
        {
            _logger.LogInformation("Skipping initialization because it is not enabled");
        }

        // migrations
        if (_config.MigrationsEnabled())
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync(stoppingToken);
            migrationsPerformed = true;
        }
        else
        {
            _logger.LogInformation("Skipping migrations because it is not enabled");
        }

        if (!initializationPerformed && !migrationsPerformed)
        {
            _logger.LogError("No initialization or migrations occurred because they are not enabled");
            StopApplication(exitCode: 1);
            return;
        }

        StopApplication(exitCode: 0);
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        Environment.ExitCode = _exitCode.GetValueOrDefault(-1);
        return base.StopAsync(cancellationToken);
    }

    private void StopApplication(int? exitCode = null)
    {
        if (exitCode.HasValue) _exitCode = exitCode.Value;
        _hostApplicationLifetime.StopApplication();
    }

    private async Task<bool> PerformInitialization(string dbProvider, string connectionString, CancellationToken cancellationToken)
    {
        if (dbProvider == DbProviders.SqlServer)
        {
            if (connectionString == MigrationsConnectionStringSentinel)
            {
                connectionString = _config.GetConnectionStringMigrations();
                if (connectionString == null)
                {
                    _logger.LogError("Connection string for initialization is '{MigrationsConnectionStringSentinel}' but no connection string for migrations could be determined", MigrationsConnectionStringSentinel);
                    StopApplication(exitCode: 1);
                    return false;
                }
                _logger.LogDebug("Using migrations connection string for initialization");
            }

            using var scope = _serviceProvider.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
            var request = new InitializeApplicationDatabaseRequest
            {
                ConnectionString = connectionString
            };
            await mediator.Send(request: request, cancellationToken: cancellationToken);
            return true;
        }
        else
        {
            _logger.LogWarning("Initialization will be skipped as the specified database provider does not currently support it");
        }
        return false;
    }
}