using FluentValidation;
using FluentValidation.Validators;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using System.Reflection;

namespace Desic.Api.Common;

// adds the length and pattern rules of a model's FluentValidation validator to the string properties of its schema;
// other rules (e.g. Must) and conditional ones can't be described, so input that matches the schema can still be invalid
internal sealed class OpenApiValidationRules : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        if (context.JsonPropertyInfo is not null || schema.Properties is null) return Task.CompletedTask;
        if (context.ApplicationServices.GetService(typeof(IValidator<>).MakeGenericType(context.JsonTypeInfo.Type)) is not IValidator validator) return Task.CompletedTask;

        foreach (var rule in validator.CreateDescriptor().Rules)
        {
            if (rule.HasCondition || rule.HasAsyncCondition || rule.RuleSets is { Length: > 0 }) continue;
            var jsonProperty = context.JsonTypeInfo.Properties.FirstOrDefault(x => x.AttributeProvider is MemberInfo member && member.Name == rule.Member?.Name);
            if (jsonProperty is null || !schema.Properties.TryGetValue(jsonProperty.Name, out var value)) continue;
            if (value is not OpenApiSchema property || property.Type?.HasFlag(JsonSchemaType.String) != true) continue;

            foreach (var component in rule.Components.Where(x => !x.HasCondition && !x.HasAsyncCondition)) Apply(component.Validator, property);
        }
        return Task.CompletedTask;
    }

    private static void Apply(IPropertyValidator validator, OpenApiSchema property)
    {
        switch (validator)
        {
            case INotEmptyValidator:
                property.MinLength = Math.Max(property.MinLength ?? 0, 1);
                break;
            case ILengthValidator length:
                if (length.Min > 0) property.MinLength = Math.Max(property.MinLength ?? 0, length.Min);
                if (length.Max > 0) property.MaxLength = Math.Min(property.MaxLength ?? int.MaxValue, length.Max); // -1: no maximum
                break;
            case IRegularExpressionValidator regularExpression:
                property.Pattern = regularExpression.Expression;
                break;
        }
    }
}
