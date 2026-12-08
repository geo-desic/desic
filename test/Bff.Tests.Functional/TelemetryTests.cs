using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using System.Reflection;

namespace Desic.Bff.Tests.Functional;

// the service defaults are the same for the api
public class TelemetryTests
{
    [Theory]
    [InlineData(typeof(LoggerProvider))]
    [InlineData(typeof(MeterProvider))]
    [InlineData(typeof(TracerProvider))]
    public void AddServiceDefaults_AllTelemetry_IncludesVersion(Type providerType)
    {
        // arrange
        var expectedVersion = Assembly.GetEntryAssembly()!.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion; // the test project
        var builder = Host.CreateEmptyApplicationBuilder(settings: null);

        // act
        builder.AddServiceDefaults();
        using var host = builder.Build();

        // assert
        var provider = (BaseProvider)host.Services.GetRequiredService(providerType);
        provider.GetResource().Attributes.Should().ContainSingle(x => x.Key == "service.version").Which.Value.Should().Be(expectedVersion);
    }
}
