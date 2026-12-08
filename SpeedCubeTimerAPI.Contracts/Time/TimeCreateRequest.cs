using SpeedCubeTimerAPI.Contracts.Enums;

namespace SpeedCubeTimerAPI.Contracts.Time;

public sealed record TimeCreateRequest(
    long? RawMilliseconds,
    PenaltyDto? Penalty,
    PenaltyDto? InspectionPenalty,
    int? PenaltySeconds,
    string? ScrambleMovements,
    string? Comment,
    string? Solution,
    int? MultiSolved,
    int? MultiAttempted);