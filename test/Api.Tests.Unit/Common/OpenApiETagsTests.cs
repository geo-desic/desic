using AwesomeAssertions;
using Desic.Api.Common;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Desic.Api.Tests.Unit.Common;

public class OpenApiETagsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TransformAsync_Responses_ETagOnlyAddedToSuccessfulOnesOfActionsWithAttribute(bool hasAttribute)
    {
        // arrange
        var operation = new OpenApiOperation { Responses = new OpenApiResponses { ["200"] = new OpenApiResponse(), ["404"] = new OpenApiResponse() } };

        // act
        await Transform(operation, hasAttribute ? [new ReturnsETagAttribute()] : []);

        // assert
        (operation.Responses["200"].Headers?.ContainsKey(Headers.Keys.ETag) ?? false).Should().Be(hasAttribute);
        operation.Responses["404"].Headers.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task TransformAsync_IfMatchParameter_RequiredAndDescribed()
    {
        // arrange
        var ifMatch = new OpenApiParameter { Name = Headers.Keys.IfMatch, In = ParameterLocation.Header };
        var other = new OpenApiParameter { Name = Headers.Keys.Prefer, In = ParameterLocation.Header };

        // act
        await Transform(new OpenApiOperation { Parameters = [ifMatch, other] }, []);

        // assert
        ifMatch.Required.Should().BeTrue();
        ifMatch.Description.Should().Contain(Headers.Keys.ETag);
        other.Required.Should().BeFalse();
    }

    private static Task Transform(OpenApiOperation operation, IList<object> metadata)
    {
        var context = new OpenApiOperationTransformerContext
        {
            DocumentName = "v1",
            Description = new ApiDescription { ActionDescriptor = new ActionDescriptor { EndpointMetadata = metadata } },
            ApplicationServices = new ServiceCollection().BuildServiceProvider(),
        };
        return new OpenApiETags().TransformAsync(operation, context, TestContext.Current.CancellationToken);
    }
}
