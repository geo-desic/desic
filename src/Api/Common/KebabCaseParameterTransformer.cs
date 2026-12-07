using System.Text.Json;

namespace Desic.Api.Common;

// converts route tokens such as [controller] to kebab-case, e.g. EntityTypes => entity-types
internal sealed class KebabCaseParameterTransformer : IOutboundParameterTransformer
{
    public string? TransformOutbound(object? value)
        => value?.ToString() is { } text ? JsonNamingPolicy.KebabCaseLower.ConvertName(text) : null;
}
