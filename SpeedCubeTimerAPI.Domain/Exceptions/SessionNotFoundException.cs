namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class SessionNotFoundException()
    : DomainException("SESSION_NOT_FOUND", "The session does not exist or does not belong to this cube");