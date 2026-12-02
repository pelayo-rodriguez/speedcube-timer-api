using System.Text.Json.Serialization.Metadata;

namespace SpeedCubeTimerAPI.Contracts.Optional;

public static class OptionalJson
{
    /// <summary>
    /// Only write on the JSON if the value was present
    /// </summary>
    public static void SkipAbsent(JsonTypeInfo typeInfo)
    {
        foreach (var propertyInfo in typeInfo.Properties)
        {
            // Serialize only if IsPresent = true
            if (typeof(IOptional).IsAssignableFrom(propertyInfo.PropertyType))
                propertyInfo.ShouldSerialize = (_, value) => value is IOptional { IsPresent: true };
        }
    }
}