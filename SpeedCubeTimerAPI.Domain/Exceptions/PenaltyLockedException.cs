namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class PenaltyLockedException()
    : DomainException("PENALTY_LOCKED", "A penalty given during inspection cannot be edited");