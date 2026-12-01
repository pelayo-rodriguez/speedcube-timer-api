using SpeedCubeTimerAPI.Domain.Enums;

namespace SpeedCubeTimerAPI.Domain.ValueObjects;

public static class WcaEvents
{
    /// <returns>True if the event is allowed for that cube type, false otherwise</returns>
    public static bool IsAllowed(SessionEvent? sessionEvent, CubeType cubeType) => sessionEvent switch
    {
        null => true,
        SessionEvent.OneHanded => cubeType == CubeType.ThreeByThree,
        SessionEvent.Blindfolded => cubeType is CubeType.ThreeByThree or CubeType.FourByFour or CubeType.FiveByFive,
        SessionEvent.MultiBlind => cubeType == CubeType.ThreeByThree,
        SessionEvent.FewestMoves => cubeType == CubeType.ThreeByThree,
        _ => false
    };
    
    /// <summary>
    /// Returns the event only if it fits the <see cref="CubeType"/> otherwise it returns null
    /// </summary>
    public static SessionEvent? Fit(SessionEvent? sessionEvent, CubeType cubeType) => IsAllowed(sessionEvent, cubeType) ? sessionEvent : null;
}