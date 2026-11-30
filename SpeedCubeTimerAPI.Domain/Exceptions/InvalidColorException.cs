namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class InvalidColorException(string message, string? field = null) :
    DomainException("INVALID_COLOR", 400, message, field);