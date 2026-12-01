using SpeedCubeTimerAPI.Domain.Enums;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.ValueObjects;

namespace SpeedCubeTimerAPI.Domain.Entities;

public sealed class Session : Entity<Guid>
{
    public const int MaxNameLength = 100;
    
    public Guid CubeId { get; private set; }
    public string? Name { get; private set; }
    
    // Null is normal, if the event doesn't fit the cubeType then it is stored as null
    public SessionEvent? Event { get; private set; }

    // Empty constructor for EF
    private Session() : base(Guid.Empty, default)
    {
        
    }

    private Session(Guid id, Guid cubeId, string? name, SessionEvent? sessionEvent, DateTimeOffset createdAt) : base(id,
        createdAt)
    {
        CubeId = cubeId;
        Name = name;
        Event = sessionEvent;
    }

    public static Session Create(Guid cubeId, string? name, SessionEvent? sessionEvent, CubeType cubeType, DateTimeOffset createdAt)
        => new(Guid.CreateVersion7(createdAt), cubeId, ValidateName(name), WcaEvents.Fit(sessionEvent, cubeType), createdAt);
    
    public static string? ValidateName(string? name)
        => TextRules.Require(name, ErrorFields.Name, 1, MaxNameLength, (message, field) => new InvalidSessionException(message, field));

    /// <summary>
    /// Updates the name and/or the event, if the event doesn't fit the cubeType it becomes null
    /// </summary>
    /// <param name="data">The event data</param>
    /// <param name="cubeType">The cube type</param>
    public void UpdateData(SessionData data, CubeType cubeType)
    {
        // If the name was received in the data, even as null, then update the name (null clears it)
        var validName = data.HasName ? ValidateName(data.Name) : Name;
        
        Name = validName;
        
        // If the received data has the event, update the event
        if (data.HasEvent)
            Event = WcaEvents.Fit(data.Event, cubeType);
    }

    /// <summary>
    /// Clears the event if the event no longer fits the new cubeType
    /// </summary>
    public bool ClearEventIfIncompatible(CubeType cubeType)
    {
        if (WcaEvents.IsAllowed(Event, cubeType))
            return false;
        
        Event = null;
        return true;
    }
}