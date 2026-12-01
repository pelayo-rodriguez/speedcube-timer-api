using SpeedCubeTimerAPI.Domain.Enums;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed record NewTime(
    long? RawMilliseconds,
    Penalty Penalty,
    Penalty InspectionPenalty,
    string? ScrambleMovements = null,
    string? Comment = null,
    int? PenaltySeconds = null,
    string? Solution = null,
    int? MultiSolved = null,
    int? MultiAttempted = null);