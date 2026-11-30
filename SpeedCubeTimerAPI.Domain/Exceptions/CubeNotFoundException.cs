namespace SpeedCubeTimerAPI.Domain.Exceptions;

public class CubeNotFoundException(string message = "The cube does not exist") 
    : DomainException("CUBE_NOT_FOUND", 404, message);