namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class TimeNotFoundException(string message = "The time does not exist")
    : DomainException("TIME_NOT_FOUND", 404, message);