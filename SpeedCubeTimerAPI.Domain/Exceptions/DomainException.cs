namespace SpeedCubeTimerAPI.Domain.Exceptions;

public abstract class DomainException(string code, int statusCode, string message, string? field = null, string? reason = null)
    : Exception(message)
{
    public string ErrorCode { get; } = code;
    public int StatusCode { get; } = statusCode;
    
    // For the JSON
    public string? Field { get; } = field;
    public string? Reason { get; } = reason;
    
    // If we only get the code, the error gets shown with no details
    public ErrorDetail? ToDetail() => Field is null && Reason is null ? 
        null : new ErrorDetail(ErrorCode, Field, Reason);
}