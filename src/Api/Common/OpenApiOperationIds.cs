using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Desic.Api.Common;

// gives each operation an id based on its controller and action (e.g. Users_Get), which client generators use to name the methods
// (many split it at the underscore, e.g. into a Users client with a Get method); an id set explicitly (the name of the route) is kept
internal sealed class OpenApiOperationIds : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor is ControllerActionDescriptor action) operation.OperationId ??= $"{action.ControllerName}_{action.ActionName}";
        return Task.CompletedTask;
    }
}
