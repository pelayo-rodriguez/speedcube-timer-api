namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class SessionNotFoundException(string message = "The session does not exist or is not associated to this cube")
    : DomainException("SESSION_NOT_FOUND", 404, message);