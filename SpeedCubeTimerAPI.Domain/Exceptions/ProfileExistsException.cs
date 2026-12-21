namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class ProfileExistsException() : DomainException("PROFILE_EXISTS", "The profile already exists");