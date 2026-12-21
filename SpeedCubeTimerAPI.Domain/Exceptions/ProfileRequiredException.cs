namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class ProfileRequiredException() : DomainException("PROFILE_REQUIRED", "A profile is required");