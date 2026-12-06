namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class TimeNotFoundException()
    : DomainException("TIME_NOT_FOUND", "The time doesn't exist");