using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface ISessionRepository
{
    Task<Session?> FindByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Session>> ListByCubeAsync(Guid cubeId, CancellationToken ct);
    Task<Session> SaveAsync(Session session, CancellationToken ct);
    
    // This also deletes the times of the session
    Task DeleteAsync(Session session, CancellationToken ct);
}