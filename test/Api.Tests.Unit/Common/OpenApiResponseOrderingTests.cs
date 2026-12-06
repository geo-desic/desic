using AwesomeAssertions;
using Desic.Api.Common;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Desic.Api.Tests.Unit.Common;

public class OpenApiResponseOrderingTests
{
    [Fact]
    public async Task TransformAsync_ResponsesOutOfOrder_OrderedByStatusCode()
    {
        // arrange
        var operation = new OpenApiOperation
        {
            Responses = new OpenApiResponses
            {
                ["401"] = new OpenApiResponse { Description = "Unauthorized" },
                ["403"] = new OpenApiResponse { Description = "Forbidden" },
                ["200"] = new OpenApiResponse { Description = "OK" },
                ["404"] = new OpenApiResponse { Description = "Not Found" },
            },
        };
        var context = new OpenApiOperationTransformerContext
        {
            DocumentName = "v1",
            Description = new ApiDescription(),
            ApplicationServices = new ServiceCollection().BuildServiceProvider(),
        };

        // act
        await new OpenApiResponseOrdering().TransformAsync(operation, context, TestContext.Current.CancellationToken);

        // assert
        operation.Responses.Keys.Should().Equal("200", "401", "403", "404");
        operation.Responses["200"].Description.Should().Be("OK");
    }
}
