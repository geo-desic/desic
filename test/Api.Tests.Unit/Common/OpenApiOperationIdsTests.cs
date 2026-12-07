using AwesomeAssertions;
using Desic.Api.Common;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Desic.Api.Tests.Unit.Common;

public class OpenApiOperationIdsTests
{
    [Theory]
    [InlineData(null, "Users_Get")]
    [InlineData("explicit", "explicit")]
    public async Task TransformAsync_ControllerAction_IdSetUnlessExplicit(string? operationId, string expected)
    {
        // arrange
        var operation = new OpenApiOperation { OperationId = operationId };
        var context = new OpenApiOperationTransformerContext
        {
            DocumentName = "v1",
            Description = new ApiDescription { ActionDescriptor = new ControllerActionDescriptor { ControllerName = "Users", ActionName = "Get" } },
            ApplicationServices = new ServiceCollection().BuildServiceProvider(),
        };

        // act
        await new OpenApiOperationIds().TransformAsync(operation, context, TestContext.Current.CancellationToken);

        // assert
        operation.OperationId.Should().Be(expected);
    }
}
