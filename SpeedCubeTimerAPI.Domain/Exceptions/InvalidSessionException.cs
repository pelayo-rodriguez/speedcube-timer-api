namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class InvalidSessionException(string message, string? field = null, string? reason = null) 
    : DomainException("INVALID_SESSION", message, field, reason);