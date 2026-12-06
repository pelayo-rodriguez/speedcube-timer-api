using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface IRepository<T> where T : Entity<Guid>
{
    Task<T?> FindByIdAsync(Guid id, CancellationToken ct);
    void Add(T entity);
    void Remove(T entity);
}