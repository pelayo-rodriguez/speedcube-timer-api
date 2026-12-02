using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpeedCubeTimerAPI.Contracts.Optional;

// Factory to build the right converter at runtime for each property  
public sealed class OptionalJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Optional<>);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        /*
         * typeToConvert -> Optional<string>
         * typeToConvert.GetGenericArguments()[0] -> string
         */
        var valueType = typeToConvert.GetGenericArguments()[0];
        var converterType = typeof(OptionalJsonConverter<>).MakeGenericType(valueType);
        return (Activator.CreateInstance(converterType) as  JsonConverter)!; // OptionalJsonConverter<string>
    }
}