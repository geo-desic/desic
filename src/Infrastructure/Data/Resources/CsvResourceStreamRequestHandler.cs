using CsvHelper;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace Desic.Infrastructure.Data.Resources;

/// <summary>
/// Streams records of type <typeparamref name="T"/> from a csv embedded resource.
/// </summary>
/// <remarks>
/// Column mapping is resolved by CsvHelper's source generator: <typeparamref name="T"/> must either be a partial class marked
/// with <c>[CsvRecord]</c>, or have a corresponding partial map class marked with <c>[CsvRecordMap(typeof(T))]</c>.
/// Numbers and dates are parsed using the invariant culture (CsvHelper default).
/// </remarks>
public class CsvResourceStreamRequestHandler<T>(ILogger<CsvResourceStreamRequestHandler<T>> logger)
{
    private readonly ILogger<CsvResourceStreamRequestHandler<T>> _logger = logger;

    public async IAsyncEnumerable<T> Handle(CsvResourceStreamRequest<T> request, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        request.Encoding ??= System.Text.Encoding.UTF8;
        _logger.LogDebug("Creating stream for resource {ResourceName} in {AssemblyName}", request.ResourceName, request.Assembly.FullName);
        using var stream = request.Assembly.GetManifestResourceStream(request.ResourceName);
        if (stream == null)
        {
            _logger.LogError("Stream for resource {ResourceName} is null", request.ResourceName);
            throw new ArgumentException("Invalid resource name", nameof(request));
        }
        _logger.LogDebug("Creating stream reader with encoding {EncodingName} for previously created stream", request.Encoding.EncodingName);
        using var streamReader = new StreamReader(stream, request.Encoding);
        _logger.LogTrace("Creating csv reader for previously created stream reader");
        await using var csvReader = CsvReader.Create(streamReader);
        await foreach (var record in csvReader.GetRecordsAsync<T>(cancellationToken))
        {
            yield return record;
        }
    }
}
