using AwesomeAssertions;
using Desic.Domain.Common.Entities;
using Desic.Domain.Iso3166Countries;
using Desic.Infrastructure.Data.Iso3166Countries;
using Desic.Infrastructure.Data.Resources;
using Microsoft.Extensions.Logging.Testing;

namespace Desic.Infrastructure.Tests.Unit.Data.Iso3166Countries;

/// <summary>
/// Reads the real embedded iso-3166-countries.csv resource to verify the CsvHelper (source generated) mapping.
/// </summary>
public class Iso3166CountriesResourceStreamRequestHandlerTests
{
    private readonly FakeLogger<CsvResourceStreamRequestHandler<Iso3166Country>> _logger = new();

    private const int ExpectedRecordCount = 249;

    public class Iso3166CountriesResourceStreamRequestHandlerTests001 : Iso3166CountriesResourceStreamRequestHandlerTests
    {
        [Fact]
        public async Task Handle_EmbeddedResource_ExpectedRecordCount()
        {
            // act
            var records = await ReadAllRecords();

            // assert
            records.Should().HaveCount(ExpectedRecordCount);
        }
    }

    public class Iso3166CountriesResourceStreamRequestHandlerTests002 : Iso3166CountriesResourceStreamRequestHandlerTests
    {
        [Theory]
        [InlineData(4, "af", "afg", "Afghanistan")] // first record
        [InlineData(68, "bo", "bol", "Bolivia, Plurinational State of")] // quoted value containing a comma
        [InlineData(840, "us", "usa", "United States of America")] // quoted value
        public async Task Handle_EmbeddedResource_CsvColumnsMappedToExpectedProperties(int isoId, string alpha2, string alpha3, string name)
        {
            // act
            var records = await ReadAllRecords();

            // assert
            var record = records.Should().ContainSingle(x => x.IsoId == isoId).Subject;
            record.Alpha2.Should().Be(alpha2);
            record.Alpha3.Should().Be(alpha3);
            record.Name.Should().Be(name);
        }
    }

    public class Iso3166CountriesResourceStreamRequestHandlerTests003 : Iso3166CountriesResourceStreamRequestHandlerTests
    {
        [Fact]
        public async Task Handle_EmbeddedResource_InheritedEntityMembersNotMapped()
        {
            // act
            var records = await ReadAllRecords();

            // assert
            records.Should().AllSatisfy(x =>
            {
                x.Id.Should().BeEmpty(because: $"the csv '{nameof(Iso3166CountryCsvMap.IsoId)}' column must not be mapped to {nameof(BaseEntity)}.{nameof(BaseEntity.Id)}");
                x.CreatedById.Should().BeEmpty();
                x.CreatedOn.Should().Be(default);
                x.DeletedOn.Should().BeNull();
                x.IsBeingSeeded.Should().BeFalse();
            });
        }
    }

    public class Iso3166CountriesResourceStreamRequestHandlerTests004 : Iso3166CountriesResourceStreamRequestHandlerTests
    {
        [Theory]
        [InlineData(248, "Åland Islands")]
        [InlineData(384, "Côte d'Ivoire")]
        [InlineData(531, "Curaçao")]
        [InlineData(638, "Réunion")]
        [InlineData(652, "Saint Barthélemy")]
        [InlineData(792, "Türkiye")]
        public async Task Handle_EmbeddedResource_NonAsciiNamesDecodedCorrectly(int isoId, string name)
        {
            // act
            var records = await ReadAllRecords();

            // assert
            records.Should().ContainSingle(x => x.IsoId == isoId).Which.Name.Should().Be(name);
        }
    }

    private async Task<List<Iso3166Country>> ReadAllRecords()
    {
        var handler = new Iso3166CountriesResourceStreamRequestHandler(logger: _logger);
        var request = new Iso3166CountriesResourceStreamRequest
        {
            Assembly = typeof(Infrastructure.IAssemblyReference).Assembly,
            ResourceName = SeedIso3166CountriesRequestHandler.CsvResourceName,
        };
        var records = new List<Iso3166Country>();
        await foreach (var item in handler.Handle(request: request, cancellationToken: TestContext.Current.CancellationToken))
        {
            records.Add(item);
        }
        return records;
    }
}
