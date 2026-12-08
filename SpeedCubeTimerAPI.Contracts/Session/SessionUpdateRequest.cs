using SpeedCubeTimerAPI.Contracts.Enums;
using SpeedCubeTimerAPI.Contracts.Optional;

namespace SpeedCubeTimerAPI.Contracts.Session;

public sealed record SessionUpdateRequest
{
    public Optional<string?> Name { get; init; }
    public Optional<SessionEventDto?> Event { get; init; }
}