using Desic.Application.Common.Behaviors;
using DispatchR.Extensions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Desic.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddDispatchR(options =>
            {
                options.Assemblies.Add(typeof(IAssemblyReference).Assembly);
                options.RegisterPipelines = true;
                options.PipelineOrder = [typeof(LoggingBehavior<,>), typeof(ValidationBehavior<,>)];
            })
            .AddValidatorsFromAssemblyContaining<IAssemblyReference>();
    }
}
