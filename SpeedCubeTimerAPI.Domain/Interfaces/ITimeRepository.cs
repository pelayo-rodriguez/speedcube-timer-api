using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface ITimeRepository
{
    Task<Time?> FindByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Time>> ListBySessionAsync(Guid sessionId, CancellationToken ct);
    Task<Time> SaveAsync(Time time, CancellationToken ct);
    Task DeleteAsync(Time time, CancellationToken ct);
}