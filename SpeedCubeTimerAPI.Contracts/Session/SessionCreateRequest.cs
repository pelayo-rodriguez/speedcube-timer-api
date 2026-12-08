using SpeedCubeTimerAPI.Contracts.Enums;

namespace SpeedCubeTimerAPI.Contracts.Session;

public sealed record SessionCreateRequest(string? Name, SessionEventDto? Event);