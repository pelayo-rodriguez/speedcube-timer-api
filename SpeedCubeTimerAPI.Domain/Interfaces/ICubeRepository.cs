using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface ICubeRepository
{
    Task<Cube?> FindByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Cube>> ListAsync(CancellationToken ct);
    Task<Cube> SaveAsync(Cube cube, CancellationToken ct);
   
    // This also deletes the sessions and the times for the cube
    Task DeleteAsync(Cube cube, CancellationToken ct);
}