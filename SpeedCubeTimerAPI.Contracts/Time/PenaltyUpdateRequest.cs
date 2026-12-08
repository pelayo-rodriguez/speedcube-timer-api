using SpeedCubeTimerAPI.Contracts.Enums;
using SpeedCubeTimerAPI.Contracts.Optional;

namespace SpeedCubeTimerAPI.Contracts.Time;

public sealed record PenaltyUpdateRequest(PenaltyDto? Penalty)
{
    public Optional<int?> PenaltySeconds { get; init; }
}