using SpeedCubeTimerAPI.Contracts.Enum;

namespace SpeedCubeTimerAPI.Contracts.Session;

public sealed record SessionCreateRequest(string? Name, SessionEventDto? Event);