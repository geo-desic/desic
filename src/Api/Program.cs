using Desic.Api.BackgroundServices;
using Desic.Api.Common;
using Desic.Api.HealthChecks;
using Desic.Application;
using Desic.Domain;
using Desic.Infrastructure;
using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.Providers;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json.Serialization;
using SqliteExceptionProcessor = EntityFramework.Exceptions.Sqlite.ExceptionProcessorExtensions;
using SqlServerExceptionProcessor = EntityFramework.Exceptions.SqlServer.ExceptionProcessorExtensions;

using var loggerFactory = LoggerFactory.Create(loggingBuilder =>
{
    loggingBuilder.SetMinimumLevel(LogLevel.Information);
    loggingBuilder.AddConsole();
    loggingBuilder.AddDebug();
});

ILogger logger = loggerFactory.CreateLogger("BeforeAppBuilt");

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

var dbProvider = config.GetValue("DbProvider", DbProviders.SqlServer)!;
logger.LogInformation("Database provider determined from configuration: {DbProvider}", dbProvider);

var httpLoggingEnabled = config.GetValue("HttpLogging:Enabled", false);
logger.LogInformation("Http logging enabled value determined from configuration: {HttpLoggingEnabled}", httpLoggingEnabled);

logger.LogInformation("Starting configuration of the web application builder");

builder.AddServiceDefaults();

// source: https://devblogs.microsoft.com/ise/next-level-clean-architecture-boilerplate/
builder.Services
    .AddDomain()
    .AddApplication()
    .AddInfrastructure();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    _ = dbProvider switch
    {
        DbProviders.Sqlite => SqliteExceptionProcessor.UseExceptionProcessor(options.UseSqlite(config.GetConnectionString(DbProviders.Sqlite))),
        DbProviders.SqlServer => SqlServerExceptionProcessor.UseExceptionProcessor(options.UseSqlServer(config.GetSqlServerConnectionString(ConnectionStringType.Api))),
        _ => throw new NotSupportedException($"Unsupported db provider: {dbProvider}"),
    };
    if (config.GetValue("Databases:Application:EnableSensitiveDataLogging", false))
    {
        options.EnableSensitiveDataLogging();
    }
});

builder.Services.AddHostedService<StartupBackgroundService>();
builder.Services.AddSingleton<StartupHealthCheck>();

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddHealthChecks()
    .AddCheck("Alive", x => HealthCheckResult.Healthy(), tags: ["live"])
    .AddDbContextCheck<ApplicationDbContext>(tags: ["ready"])
    .AddCheck<StartupHealthCheck>("Startup", tags: ["ready"]);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (httpLoggingEnabled)
{
    builder.Services.AddHttpLogging(logging =>
    {
        logging.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders | HttpLoggingFields.ResponsePropertiesAndHeaders | HttpLoggingFields.Duration;
        logging.CombineLogs = true;
    });
}

logger.LogInformation("Completed configuration of the web application builder");

var app = builder.Build();
logger = app.Logger;

app.Logger.LogInformation("Built the web application");

var isDevelopment = app.Environment.IsDevelopment();
app.Logger.LogInformation("Application environment: {AppEnvironmentName}", app.Environment.EnvironmentName);
app.Logger.LogInformation("Application is development: {AppIsDevelopment}", isDevelopment);

app.Logger.LogInformation("Configuring the app to use exception handling");
app.UseExceptionHandler();

app.MapDefaultEndpoints();

if (httpLoggingEnabled)
{
    app.Logger.LogInformation("Configuring the app to use http logging");
    app.UseHttpLogging();
}

if (isDevelopment)
{
    app.Logger.LogInformation("Configuring the app for mapping open api");
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Logger.LogInformation("Configuring the app to use https redirection");
app.UseHttpsRedirection();

//app.Logger.LogInformation("Configuring the app to use authentication");
//app.UseAuthentication();

app.Logger.LogInformation("Configuring the app to use authorization");
app.UseAuthorization();

const string routePrefixHealth = "v1/healthz";

var endpoint = $"{routePrefixHealth}/live";
app.Logger.LogInformation("Configuring the endpoint: {Endpoint}", endpoint);
app.MapHealthChecks(endpoint, new HealthCheckOptions
{
    Predicate = _ => false
});

endpoint = $"{routePrefixHealth}/ready";
app.Logger.LogInformation("Configuring the endpoint: {Endpoint}", endpoint);
app.MapHealthChecks(endpoint, new HealthCheckOptions
{
    Predicate = healthCheck => healthCheck.Tags.Contains("ready")
});

endpoint = $"{routePrefixHealth}/report";
app.Logger.LogInformation("Configuring the endpoint: {Endpoint}", endpoint);
app.MapHealthChecks(endpoint, new HealthCheckOptions
{
    ResponseWriter = ResponseWriter.Write
});

app.Logger.LogInformation("Configuring the app to use controllers");
app.MapControllers();

app.Run();
