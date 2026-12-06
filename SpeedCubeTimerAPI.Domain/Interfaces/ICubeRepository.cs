using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface ICubeRepository : IRepository<Cube>
{
    Task<IReadOnlyList<Cube>> ListAsync(CancellationToken ct);
}