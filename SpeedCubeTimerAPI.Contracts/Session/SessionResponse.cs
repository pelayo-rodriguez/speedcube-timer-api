using SpeedCubeTimerAPI.Contracts.Enum;

namespace SpeedCubeTimerAPI.Contracts.Session;

public sealed record SessionResponse(
    Guid Id,
    Guid CubeId,
    string? Name,
    SessionEventDto? Event,
    DateTimeOffset CreatedAt);