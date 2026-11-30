namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class InvalidCubeException(string message, string? field = null, string? reason = null) :
    DomainException("INVALID_CUBE", 400, message, field, reason);