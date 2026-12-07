using AwesomeAssertions;
using Desic.Api.Common;

namespace Desic.Api.Tests.Unit.Common;

public class KebabCaseParameterTransformerTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("Users", "users")]
    [InlineData("EntityTypes", "entity-types")]
    [InlineData("Iso3166Countries", "iso3166-countries")]
    public void TransformOutbound_Value_KebabCase(string? value, string? expected)
    {
        // act
        var result = new KebabCaseParameterTransformer().TransformOutbound(value);

        // assert
        result.Should().Be(expected);
    }
}
