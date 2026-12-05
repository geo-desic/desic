using CsvHelper;
using Desic.Domain.Iso3166Countries;

namespace Desic.Infrastructure.Data.Iso3166Countries;

/// <summary>
/// CsvHelper (source generated) map for reading <see cref="Iso3166Country"/> records from iso-3166-countries.csv.
/// </summary>
/// <remarks>
/// CsvHelper treats every settable member (including inherited ones) as a required column unless it is ignored,
/// so the inherited entity/audit members that are not present in the csv are explicitly ignored below.
/// </remarks>
[CsvRecordMap(typeof(Iso3166Country))]
internal sealed partial class Iso3166CountryCsvMap
{
    // csv columns

    [CsvColumn("id")]
    public required int IsoId { get; set; }

    [CsvColumn("alpha2")]
    public required string Alpha2 { get; set; }

    [CsvColumn("alpha3")]
    public required string Alpha3 { get; set; }

    [CsvColumn("name")]
    public required string Name { get; set; }

    // inherited entity members (not in the csv)

    [CsvIgnore] public Guid Id { get; set; }
    [CsvIgnore] public Guid CreatedById { get; set; }
    [CsvIgnore] public string? CreatedByName { get; set; }
    [CsvIgnore] public Guid CreatedByTypeId { get; set; }
    [CsvIgnore] public DateTime CreatedOn { get; set; }
    [CsvIgnore] public Guid ModifiedById { get; set; }
    [CsvIgnore] public string? ModifiedByName { get; set; }
    [CsvIgnore] public Guid ModifiedByTypeId { get; set; }
    [CsvIgnore] public DateTime ModifiedOn { get; set; }
    [CsvIgnore] public Guid? DeletedById { get; set; }
    [CsvIgnore] public string? DeletedByName { get; set; }
    [CsvIgnore] public Guid? DeletedByTypeId { get; set; }
    [CsvIgnore] public DateTime? DeletedOn { get; set; }
    [CsvIgnore] public bool IsBeingSeeded { get; set; }
}
