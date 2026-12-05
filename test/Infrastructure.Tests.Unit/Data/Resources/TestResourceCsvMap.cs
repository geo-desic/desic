using CsvHelper;

namespace Desic.Infrastructure.Tests.Unit.Data.Resources;

[CsvRecordMap(typeof(TestResource))]
internal sealed partial class TestResourceCsvMap
{
    [CsvColumn("id")]
    public int Id { get; set; }

    [CsvColumn("name")]
    public required string Name { get; set; }

    [CsvColumn("value")]
    public string? Value { get; set; }
}
