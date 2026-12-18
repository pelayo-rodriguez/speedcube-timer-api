namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class InvalidUserException(string message, string? field = null, string? reason = null) : DomainException("INVALID_USER", message, field, reason);