using Microsoft.AspNetCore.OpenApi;
using System.Text.Json.Serialization.Metadata;

namespace Desic.Api.Common;

// the Application models are suffixed "Model" (e.g. UserModel) so they don't clash with the Domain entities of the same name;
// that suffix is an implementation detail, so the OpenAPI schemas keep the plain names (e.g. "User"), see OpenApiOptions.CreateSchemaReferenceId
internal static class OpenApiSchemaReferenceIds
{
    internal const string ApplicationModelSuffix = "Model";

    public static string? Create(JsonTypeInfo jsonTypeInfo)
    {
        var result = OpenApiOptions.CreateDefaultSchemaReferenceId(jsonTypeInfo);
        if (result is null || jsonTypeInfo.Type.Assembly != typeof(Application.IAssemblyReference).Assembly) return result;
        return result.Length > ApplicationModelSuffix.Length && result.EndsWith(ApplicationModelSuffix, StringComparison.Ordinal)
            ? result[..^ApplicationModelSuffix.Length]
            : result;
    }
}
