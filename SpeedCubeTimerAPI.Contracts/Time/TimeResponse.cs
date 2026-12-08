using SpeedCubeTimerAPI.Contracts.Enums;

namespace SpeedCubeTimerAPI.Contracts.Time;

public sealed record TimeResponse(
    Guid Id,
    Guid CubeId,
    Guid SessionId,
    long? RawMilliseconds,
    PenaltyDto Penalty,
    PenaltyDto InspectionPenalty,
    bool PenaltyLocked,
    int? PenaltySeconds,
    long? EffectiveMilliseconds,
    string? ScrambleMovements,
    string? Comment,
    string? Solution,
    int? MultiSolved,
    int? MultiAttempted,
    DateTimeOffset CreatedAt);