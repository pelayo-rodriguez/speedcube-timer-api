using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface ISessionRepository : IRepository<Session>
{
    Task<IReadOnlyList<Session>> ListByCubeAsync(Guid cubeId, CancellationToken ct);
}