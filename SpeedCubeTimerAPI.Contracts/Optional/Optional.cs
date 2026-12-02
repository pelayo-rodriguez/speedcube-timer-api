using System.Text.Json.Serialization;

namespace SpeedCubeTimerAPI.Contracts.Optional;

/*
 * Used for the PATCH:
 * If it is missing from the JSON -> IsPresent = false
 * If it is null on the JSON -> IsPresent = true, Value = null (Used for deletion)
 * If it has a non null value -> IsPresent = true, Value = value (Update the value)
 */
[JsonConverter(typeof(OptionalJsonConverterFactory))]
public readonly struct Optional<T> : IOptional
{
    private readonly T _value;
    public bool IsPresent { get; }
    public static Optional<T> Absent => default;

    public Optional(T value)
    {
        _value = value;
        IsPresent = true;
    }
    
    public T Value => _value;
    public T Or(T fallback) => IsPresent ? _value : fallback;
    public static implicit operator Optional<T>(T value) => new(value);
    public override string ToString() => IsPresent ? $"Optional({_value})" : "Optional(absent)";
}