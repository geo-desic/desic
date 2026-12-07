using AwesomeAssertions;
using Desic.Api.Common;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Desic.Api.Tests.Unit.Common;

public class OpenApiCreatedResponsesTests
{
    [Fact]
    public async Task TransformAsync_CreatedWithoutPreferParameter_OnlyHeadersAdded()
    {
        // arrange
        var operation = NewOperation("201");

        // act
        await Transform(operation);

        // assert
        var response = operation.Responses!["201"];
        response.Headers!.Keys.Should().BeEquivalentTo("Location", Headers.Keys.EntityId);
        response.Description.Should().Be("original");
    }

    [Fact]
    public async Task TransformAsync_CreatedWithPreferParameter_OptionalBodyDescribed()
    {
        // arrange
        var operation = NewOperation("201");
        var parameter = new OpenApiParameter { Name = Headers.Keys.Prefer, In = ParameterLocation.Header };
        operation.Parameters = [parameter];

        // act
        await Transform(operation);

        // assert
        var response = operation.Responses!["201"];
        response.Headers!.Keys.Should().BeEquivalentTo("Location", Headers.Keys.EntityId);
        response.Description.Should().Contain(Headers.Values.PreferRepresentation);
        parameter.Description.Should().Contain(Headers.Values.PreferRepresentation);
    }

    [Fact]
    public async Task TransformAsync_NotCreated_Unchanged()
    {
        // arrange
        var operation = NewOperation("200");

        // act
        await Transform(operation);

        // assert
        var response = operation.Responses!.Should().ContainSingle().Which.Value;
        response.Headers.Should().BeNullOrEmpty();
        response.Description.Should().Be("original");
    }

    private static OpenApiOperation NewOperation(string statusCode)
        => new() { Responses = new OpenApiResponses { [statusCode] = new OpenApiResponse { Description = "original" } } };

    private static Task Transform(OpenApiOperation operation)
    {
        var context = new OpenApiOperationTransformerContext
        {
            DocumentName = "v1",
            Description = new ApiDescription(),
            ApplicationServices = new ServiceCollection().BuildServiceProvider(),
        };
        return new OpenApiCreatedResponses().TransformAsync(operation, context, TestContext.Current.CancellationToken);
    }
}
