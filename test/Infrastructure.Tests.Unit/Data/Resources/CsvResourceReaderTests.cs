using AwesomeAssertions;
using Desic.Infrastructure.Data.Resources;
using Microsoft.Extensions.Logging.Testing;
using System.Text;

namespace Desic.Infrastructure.Tests.Unit.Data.Resources;

public class CsvResourceReaderTests
{
    private readonly FakeLogger<CsvResourceReader> _logger = new();

    private const string ResourceFileNameUtf8 = "TestResourceUtf8.csv";
    private const string ResourceFileNameUtf16Le = "TestResourceUtf16Le.csv";
    private const string ResourcePrefix = "Desic.Infrastructure.Tests.Unit.Data.Resources";
    private const string ResourceNameUtf8 = $"{ResourcePrefix}.{ResourceFileNameUtf8}";
    private const string ResourceNameUtf16Le = $"{ResourcePrefix}.{ResourceFileNameUtf16Le}";
    private const int TotalRecordCount = 5;

    [Fact]
    public async Task ReadAsync_NonExistentResource_ErrorLoggedAndExpectedException()
    {
        // arrange
        var reader = new CsvResourceReader(logger: _logger);
        var resourceName = $"{ResourcePrefix}.NonExistentResource.csv";
        var act = async () => { await foreach (var item in reader.ReadAsync<TestResource>(typeof(IAssemblyReference).Assembly, resourceName, cancellationToken: TestContext.Current.CancellationToken)) { /* nothing */ } };

        // act / assert
        await act.Should().ThrowAsync<ArgumentException>().WithMessage(expectedWildcardPattern: "Invalid resource name*");
    }

    [Fact]
    public async Task ReadAsync_ValidResourceWithNoEncodingSpecified_Utf8EncodingUsedAndExpectedRecordsReturned()
    {
        // arrange
        var reader = new CsvResourceReader(logger: _logger);
        var resourceName = ResourceNameUtf8;
        var records = new List<TestResource>();

        // act
        await foreach (var item in reader.ReadAsync<TestResource>(typeof(IAssemblyReference).Assembly, resourceName, cancellationToken: TestContext.Current.CancellationToken))
        {
            records.Add(item);
        }

        // assert
        records.Should().BeEquivalentTo(ExpectedRecords());
    }

    [Fact]
    public async Task ReadAsync_ValidResourceWithUtf16LeEncodingSpecified_ExpectedRecordsReturned()
    {
        // arrange
        var reader = new CsvResourceReader(logger: _logger);
        var encoding = Encoding.Unicode; // this is the encoding for utf 16 little endian
        var resourceName = ResourceNameUtf16Le;
        var records = new List<TestResource>();

        // act
        await foreach (var item in reader.ReadAsync<TestResource>(typeof(IAssemblyReference).Assembly, resourceName, encoding, TestContext.Current.CancellationToken))
        {
            records.Add(item);
        }

        // assert
        records.Should().BeEquivalentTo(ExpectedRecords());
    }

    private static IEnumerable<TestResource> ExpectedRecords()
    {
        for (var i = 1; i <= TotalRecordCount; ++i)
        {
            yield return new TestResource { Id = i, Name = $"Name{i}", Value = $"Value{i}" };
        }
    }
}
