using System.Text.Json;
using System.Text.Json.Serialization;

namespace SpeedCubeTimerAPI.Contracts.Optional;

/*
 * Reads and writes the Optional<T> as if it were a plain T
 * "name": "Moyu" = Optional("Moyu")
 * If the key is missing the converter never gets called, so the property keeps the default value, absent
 */
public sealed class OptionalJsonConverter<T> : JsonConverter<Optional<T>>
{
    // Without this "name": null would never reach the converter and would stay absent instead of null
    public override bool HandleNull => true;
    
    public override Optional<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => new(JsonSerializer.Deserialize<T>(ref reader, options)!);
    
    public override void Write(Utf8JsonWriter writer, Optional<T> value, JsonSerializerOptions options)
        => JsonSerializer.Serialize(writer, value.Value, options);
}