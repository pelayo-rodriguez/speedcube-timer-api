namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class InvalidColorException(string message, string? field = null, string? reason = null) :
    DomainException("INVALID_COLOR", message, field, reason);