namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class InvalidTimeException(string message, string? field = null, string? reason = null)
    : DomainException("INVALID_TIME", 400, message, field, reason);