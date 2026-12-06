using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface ITimeRepository : IRepository<Time>
{
    Task<IReadOnlyList<Time>> ListBySessionAsync(Guid sessionId, CancellationToken ct);
}