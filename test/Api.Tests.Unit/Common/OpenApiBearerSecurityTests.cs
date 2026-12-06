using AwesomeAssertions;
using Desic.Api.Common;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Desic.Api.Tests.Unit.Common;

public class OpenApiBearerSecurityTests
{
    [Fact]
    public async Task TransformAsync_Document_BearerSchemeAddedAndRequired()
    {
        // arrange
        var document = new OpenApiDocument();
        var context = new OpenApiDocumentTransformerContext
        {
            DocumentName = "v1",
            DescriptionGroups = [],
            ApplicationServices = new ServiceCollection().BuildServiceProvider(),
        };

        // act
        await new OpenApiBearerSecurity().TransformAsync(document, context, TestContext.Current.CancellationToken);

        // assert
        document.Components!.SecuritySchemes.Should().ContainKey("Bearer").WhoseValue.Type.Should().Be(SecuritySchemeType.Http);
        document.Security.Should().ContainSingle().Which.Keys.Should().ContainSingle().Which.Reference.Id.Should().Be("Bearer");
    }
}
