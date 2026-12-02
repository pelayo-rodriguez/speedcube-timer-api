using SpeedCubeTimerAPI.Contracts.Optional;

namespace SpeedCubeTimerAPI.Contracts.Time;

public sealed record ResultUpdateRequest
{
    public Optional<string?> Solution { get; init; }
    public Optional<int?> MultiSolved { get; init; }
    public Optional<int?> MultiAttempted { get; init; }
}