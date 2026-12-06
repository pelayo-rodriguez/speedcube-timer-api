namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class InvalidCubeException(string message, string? field = null, string? reason = null) :
    DomainException("INVALID_CUBE", message, field, reason);