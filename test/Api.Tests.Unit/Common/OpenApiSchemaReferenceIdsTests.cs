using AwesomeAssertions;
using Desic.Api.Common;
using Desic.Application.EntityTypes;
using Desic.Application.Iso3166Countries;
using Desic.Application.Users;
using Desic.Application.Users.Create;
using System.Text.Json;

namespace Desic.Api.Tests.Unit.Common;

public class OpenApiSchemaReferenceIdsTests
{
    [Theory]
    [InlineData(typeof(UserModel), "User")]
    [InlineData(typeof(EntityTypeModel), "EntityType")]
    [InlineData(typeof(Iso3166CountryModel), "Iso3166Country")]
    public void Create_ApplicationModel_ModelSuffixRemoved(Type type, string expected)
    {
        // act
        var result = OpenApiSchemaReferenceIds.Create(JsonSerializerOptions.Default.GetTypeInfo(type));

        // assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(typeof(CreateUser), "CreateUser")] // application type without the suffix
    [InlineData(typeof(Iso3166CountryView), "Iso3166CountryView")]
    [InlineData(typeof(NonApplicationModel), "NonApplicationModel")] // suffix kept outside the application assembly
    public void Create_OtherType_DefaultIdUnchanged(Type type, string expected)
    {
        // act
        var result = OpenApiSchemaReferenceIds.Create(JsonSerializerOptions.Default.GetTypeInfo(type));

        // assert
        result.Should().Be(expected);
    }

    public sealed class NonApplicationModel
    {
        public string? Value { get; set; }
    }
}
