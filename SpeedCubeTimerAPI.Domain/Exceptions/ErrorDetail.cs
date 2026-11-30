namespace SpeedCubeTimerAPI.Domain.Exceptions;

public sealed record ErrorDetail(string Code, string? Field = null, string? Reason = null);