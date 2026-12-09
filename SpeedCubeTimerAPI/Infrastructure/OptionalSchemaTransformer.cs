using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using SpeedCubeTimerAPI.Contracts.Optional;

namespace SpeedCubeTimerAPI.Infrastructure;

/// <summary>
/// <see cref="Optional{T}"/> has its own converter so OpenApi cannot see inside and documents it as {}. This documents it as T
/// </summary>
public sealed class OptionalSchemaTransformer : IOpenApiSchemaTransformer
{
    public async Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        foreach (var property in context.JsonTypeInfo.Properties)
        {
            if (property.PropertyType.IsGenericType &&
                property.PropertyType.GetGenericTypeDefinition() == typeof(Optional<>))
            {
                var valueType = property.PropertyType.GetGenericArguments()[0];
                schema.Properties![property.Name] = await context.GetOrCreateSchemaAsync(valueType, null, cancellationToken);
            }
        }
    }
}