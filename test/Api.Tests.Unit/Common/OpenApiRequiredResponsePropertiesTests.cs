using AwesomeAssertions;
using Desic.Api.Common;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Desic.Api.Tests.Unit.Common;

public class OpenApiRequiredResponsePropertiesTests
{
    private const string Json = """
        {
          "openapi": "3.1.1",
          "info": { "title": "test", "version": "1" },
          "paths": {
            "/items": {
              "post": {
                "requestBody": { "content": { "application/json": { "schema": { "$ref": "#/components/schemas/Request" } } } },
                "responses": {
                  "200": { "description": "OK", "content": { "application/json": { "schema": { "$ref": "#/components/schemas/Response" } } } },
                  "400": { "description": "Bad Request", "content": { "application/json": { "schema": { "$ref": "#/components/schemas/Error" } } } }
                }
              }
            }
          },
          "components": {
            "schemas": {
              "Request": { "type": "object", "properties": { "value": { "type": "string" }, "shared": { "$ref": "#/components/schemas/Shared" } } },
              "Shared": { "type": "object", "properties": { "value": { "type": "string" } } },
              "Error": { "type": "object", "properties": { "value": { "type": "string" } } },
              "Response": {
                "type": "object",
                "properties": {
                  "value": { "type": "string" },
                  "nullableValue": { "type": [ "null", "string" ] },
                  "any": { },
                  "items": { "type": "array", "items": { "$ref": "#/components/schemas/Item" } },
                  "shared": { "$ref": "#/components/schemas/Shared" },
                  "nullableReference": { "oneOf": [ { "type": "null" }, { "$ref": "#/components/schemas/Nested" } ] }
                }
              },
              "Item": { "type": "object", "properties": { "value": { "type": "integer" }, "parent": { "$ref": "#/components/schemas/Response" } } },
              "Nested": { "type": "object", "properties": { "value": { "type": "string" } } }
            }
          }
        }
        """;

    [Theory]
    [InlineData("Response", "value", "items", "shared")]
    [InlineData("Item", "value", "parent")] // in an array, and refers back to the response
    [InlineData("Nested", "value")]
    [InlineData("Request")]
    [InlineData("Shared")] // also used by the request
    [InlineData("Error")]
    public async Task TransformAsync_Schema_OnlyNonNullableResponsePropertiesRequired(string schemaId, params string[] expected)
    {
        // arrange
        var document = OpenApiDocument.Parse(Json, OpenApiConstants.Json).Document!;
        var context = new OpenApiDocumentTransformerContext
        {
            DocumentName = "v1",
            DescriptionGroups = [],
            ApplicationServices = new ServiceCollection().BuildServiceProvider(),
        };

        // act
        await new OpenApiRequiredResponseProperties().TransformAsync(document, context, TestContext.Current.CancellationToken);

        // assert
        (document.Components!.Schemas![schemaId].Required ?? new HashSet<string>()).Should().BeEquivalentTo(expected);
    }
}
