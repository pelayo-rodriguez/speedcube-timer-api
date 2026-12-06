namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class InvalidTimeException(string message, string? field = null, string? reason = null)
    : DomainException("INVALID_TIME", message, field, reason);