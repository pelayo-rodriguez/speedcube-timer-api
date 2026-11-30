namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class PenaltyLockedException(string message = "A penalty created during inspection cannot be edited")
    : DomainException("PENALTY_LOCKED", 409, message);