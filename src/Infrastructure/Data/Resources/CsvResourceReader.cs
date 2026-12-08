using CsvHelper;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace Desic.Infrastructure.Data.Resources;

/// <summary>
/// Streams records from csv embedded resources.
/// </summary>
/// <remarks>
/// Column mapping is resolved by CsvHelper's source generator: the record type must either be a partial class marked
/// with <c>[CsvRecord]</c>, or have a corresponding partial map class marked with <c>[CsvRecordMap(typeof(T))]</c>.
/// Numbers and dates are parsed using the invariant culture (CsvHelper default).
/// </remarks>
public sealed class CsvResourceReader(ILogger<CsvResourceReader> logger)
{
    private readonly ILogger<CsvResourceReader> _logger = logger;

#pragma warning disable S4456 // the resource name is checked by opening the resource, which should not happen before the items are read
    public async IAsyncEnumerable<T> ReadAsync<T>(Assembly assembly, string resourceName, Encoding? encoding = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        encoding ??= Encoding.UTF8;
        _logger.LogDebug("Creating stream for resource {ResourceName} in {AssemblyName}", resourceName, assembly.FullName);
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            _logger.LogError("Stream for resource {ResourceName} is null", resourceName);
            throw new ArgumentException("Invalid resource name", nameof(resourceName));
        }
        _logger.LogDebug("Creating stream reader with encoding {EncodingName} for previously created stream", encoding.EncodingName);
        using var streamReader = new StreamReader(stream, encoding);
        _logger.LogTrace("Creating csv reader for previously created stream reader");
        await using var csvReader = CsvReader.Create(streamReader);
        await foreach (var record in csvReader.GetRecordsAsync<T>(cancellationToken))
        {
            yield return record;
        }
    }
#pragma warning restore S4456
}
