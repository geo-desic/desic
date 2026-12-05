using Desic.Application.Common.Interfaces;
using Desic.Infrastructure.Common;
using Desic.Infrastructure.Data;
using Desic.Infrastructure.Data.Interceptors;
using DispatchR.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Desic.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddOptions<SeedApplicationDatabaseOptions>().BindConfiguration(ApplicationDatabaseConfigKeys.SectionSeeding);
        services
            .AddApplicationDbContextInterceptors()
            .AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>())
            .AddDispatchR(typeof(IAssemblyReference).Assembly);
        return services;
    }

    // the services the ApplicationDbContext interceptors depend on (see DbContextOptionsBuilderExtensions.UseApplicationDbContextInterceptors);
    // TryAdd so hosts can register their own implementations (e.g. an authenticated-user aware ICurrentActor, or a fake TimeProvider) beforehand
    public static IServiceCollection AddApplicationDbContextInterceptors(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<ICurrentActor, SystemCurrentActor>();
        services.TryAddScoped<AuditingInterceptor>();
        return services;
    }
}
