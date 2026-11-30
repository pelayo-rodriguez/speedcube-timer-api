namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class InvalidSessionException(string message, string? field = null, string? reason = null) 
    : DomainException("INVALID_SESSION", 400, message, field, reason);