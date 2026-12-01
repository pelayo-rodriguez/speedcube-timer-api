namespace SpeedCubeTimerAPI.Domain.Entities;

/// <summary>
/// Kept when the key is missing
/// </summary>
public readonly record struct PenaltySecondsEdit(bool Has, int? Value)
{
    public static PenaltySecondsEdit Absent => default;
}