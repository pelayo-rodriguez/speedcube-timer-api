namespace SpeedCubeTimerAPI.Domain.Exceptions;

/// <summary>
/// The names used here must match the JSON request because the clients use them to find the field that caused the error
/// </summary>
public static class ErrorFields
{
    public const string Name = "name";
    public const string CubeType = "cubeType";
    public const string CustomType = "customType";
    public const string ColorScheme = "colorScheme";
    public const string BaseColor = "baseColor";
    public const string RawMilliseconds = "rawMilliseconds";
    public const string Penalty = "penalty";
    public const string InspectionPenalty = "inspectionPenalty";
    public const string ScrambleMovements = "scrambleMovements";
    public const string Comment = "comment";
    public const string SessionId = "sessionId";
    public const string User = "user";
    public const string Subject = "subject";
    
    // WCA Events
    public const string Event = "event";
    public const string Solution = "solution";
    public const string MultiSolved = "multiSolved";
    public const string MultiAttempted = "multiAttempted";
    public const string PenaltySeconds = "penaltySeconds";
}