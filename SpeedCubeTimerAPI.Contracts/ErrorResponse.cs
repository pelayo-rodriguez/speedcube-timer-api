using System.Text.Json.Serialization;

namespace SpeedCubeTimerAPI.Contracts;

public sealed record ErrorResponse(
    string Code,
    string Message, 
    int StatusCode,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ErrorDetailDto>? Details = null);