using SpeedCubeTimerAPI.Domain.Enums;

namespace SpeedCubeTimerAPI.Domain.Entities;

/// <summary>
/// Allows partial edits
/// </summary>
/// <param name="HasName">Used to tell the difference between not sent and null</param>
/// <param name="Name">The name</param>
/// <param name="HasEvent">Used to tell the difference between not sent and null</param>
/// <param name="Event">The event</param>
public sealed record SessionData(bool HasName, string? Name, bool HasEvent, SessionEvent? Event);