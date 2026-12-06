using Desic.Infrastructure.Data.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Desic.Infrastructure.Data;

// see DbContextOptionsBuilder.UseSeeding at https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontextoptionsbuilder.useseeding?view=efcore-10.0
public static class DbContextOptionsBuilderExtensions
{
    // requires the services registered by DependencyInjection.AddApplicationDbContextInterceptors (also part of AddInfrastructure)
    public static DbContextOptionsBuilder UseApplicationDbContextInterceptors(this DbContextOptionsBuilder options, IServiceProvider serviceProvider)
        => options.AddInterceptors(serviceProvider.GetRequiredService<AuditingInterceptor>());

    public static DbContextOptionsBuilder UseApplicationDbContextSeeding(this DbContextOptionsBuilder options, IServiceProvider serviceProvider)
    {
        // this is needed because EF tooling does not (yet?) support async
        // see https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontextoptionsbuilder.useasyncseeding?view=efcore-10.0#microsoft-entityframeworkcore-dbcontextoptionsbuilder-useasyncseeding(system-func((microsoft-entityframeworkcore-dbcontext-system-boolean-system-threading-cancellationtoken-system-threading-tasks-task))):~:text=It%20is%20recomended%20to%20also%20call%20UseSeeding(Action%3CDbContext%2CBoolean%3E)%20with%20the%20same%20logic.
        options.UseSeeding((context, seed) =>
        {
            serviceProvider.GetRequiredService<ApplicationDatabaseSeeder>().SeedAsync(CancellationToken.None).GetAwaiter().GetResult();
        });
        options.UseAsyncSeeding(async (context, seed, cancellationToken) =>
        {
            await serviceProvider.GetRequiredService<ApplicationDatabaseSeeder>().SeedAsync(cancellationToken);
        });
        return options;
    }
}
