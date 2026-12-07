using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Desic.Api.Common;

// marks the properties that successful responses always include as required: null values are omitted (see JsonIgnoreCondition in Program.cs), so that's
// every property that isn't nullable; schemas used by request bodies are left alone, since there only the C# required keyword makes a property mandatory
internal sealed class OpenApiRequiredResponseProperties : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        var operations = document.Paths.Values.SelectMany(x => x.Operations ?? []).Select(x => x.Value).ToList();
        var requestSchemas = operations.SelectMany(x => x.RequestBody?.Content?.Values ?? []).Select(x => x.Schema);
        var responseSchemas = operations.SelectMany(x => x.Responses ?? [])
            .Where(x => x.Key.StartsWith('2'))
            .SelectMany(x => x.Value.Content?.Values ?? [])
            .Select(x => x.Schema);

        var visited = new HashSet<OpenApiSchema>(ReferenceEqualityComparer.Instance);
        foreach (var schema in requestSchemas) Visit(schema, document, visited, _ => { });
        foreach (var schema in responseSchemas) Visit(schema, document, visited, SetRequired); // skips the ones already visited above
        return Task.CompletedTask;
    }

    private static void SetRequired(OpenApiSchema schema)
    {
        foreach (var (name, property) in schema.Properties ?? new Dictionary<string, IOpenApiSchema>())
        {
            if (IsNullable(property)) continue;
            schema.Required ??= new HashSet<string>();
            schema.Required.Add(name);
        }
    }

    // a nullable reference is described as one of: null or the reference; a schema without a type allows anything
    private static bool IsNullable(IOpenApiSchema schema)
        => schema is not OpenApiSchemaReference && (schema.Type is null || schema.Type.Value.HasFlag(JsonSchemaType.Null));

    private static void Visit(IOpenApiSchema? source, OpenApiDocument document, HashSet<OpenApiSchema> visited, Action<OpenApiSchema> action)
    {
        if (source is OpenApiSchemaReference reference) source = document.Components!.Schemas![reference.Reference.Id!];
        if (source is not OpenApiSchema schema || !visited.Add(schema)) return;

        action(schema);

        IEnumerable<IOpenApiSchema?> children = [.. schema.Properties?.Values ?? [], .. schema.AllOf ?? [], .. schema.AnyOf ?? [], .. schema.OneOf ?? [], schema.Items, schema.AdditionalProperties];
        foreach (var child in children) Visit(child, document, visited, action);
    }
}
