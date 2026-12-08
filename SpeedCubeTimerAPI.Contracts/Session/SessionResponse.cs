using SpeedCubeTimerAPI.Contracts.Enums;

namespace SpeedCubeTimerAPI.Contracts.Session;

public sealed record SessionResponse(
    Guid Id,
    Guid CubeId,
    string? Name,
    SessionEventDto? Event,
    DateTimeOffset CreatedAt);