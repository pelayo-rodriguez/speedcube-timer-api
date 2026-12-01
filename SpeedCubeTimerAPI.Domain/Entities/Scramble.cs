using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed record Scramble(string Movements)
{
    public const int MaxLength = 5000;

    public static Scramble? From(string? movements)
        => TextRules.Require(movements, ErrorFields.ScrambleMovements, 0, MaxLength,
            (message, field) => new InvalidTimeException(message, field)) is { } valid
            ? new Scramble(valid)
            : null;
}