namespace SpeedCubeTimerAPI.Domain.Exceptions;

public abstract class DomainException(string code, string message, string? field = null, string? reason = null)
    : Exception(message)
{
    public string ErrorCode { get; } = code;
    
    // For the JSON
    public string? Field { get; } = field;
    public string? Reason { get; } = reason;
}