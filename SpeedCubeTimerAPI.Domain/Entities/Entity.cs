namespace SpeedCubeTimerAPI.Domain.Entities;

public abstract class Entity<TId> where TId : notnull
{
    public TId Id { get; protected init; }
    public DateTimeOffset CreatedAt { get; protected init; }
    
    protected Entity(TId id, DateTimeOffset createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
    }

    public override bool Equals(object? obj)
    {
        // Objects of different type aren't equal
        if (obj is not Entity<TId> other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;
        
        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }
    
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
    
    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => Equals(left, right);
    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !Equals(left, right);
}