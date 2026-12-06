using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Desic.Api.Common;

// lists each operation's responses by status code (200, 201, 400, 401, ...): attributes inherited from ApiControllerBase (401/403)
// are otherwise listed before the action's own, and tools such as Swagger UI show the responses in document order
internal sealed class OpenApiResponseOrdering : IOpenApiOperationTransformer
{
    public Task TransformAsync(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken cancellationToken)
    {
        if (operation.Responses is { Count: > 1 } responses)
        {
            var ordered = responses.OrderBy(x => x.Key, StringComparer.Ordinal).ToList();
            responses.Clear();
            foreach (var (key, value) in ordered) responses.Add(key, value);
        }
        return Task.CompletedTask;
    }
}
