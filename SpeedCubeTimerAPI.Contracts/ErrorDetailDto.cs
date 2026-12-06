using System.Text.Json.Serialization;

namespace SpeedCubeTimerAPI.Contracts;

public sealed record ErrorDetailDto(
    string Code,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Field,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Reason);