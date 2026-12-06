namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed class CubeNotFoundException() 
    : DomainException("CUBE_NOT_FOUND", "The cube does not exist");