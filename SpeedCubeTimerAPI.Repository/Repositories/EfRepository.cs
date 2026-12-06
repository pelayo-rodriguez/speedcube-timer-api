using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public abstract class EfRepository<T>(AppDbContext db) : IRepository<T> where T : Entity<Guid>
{
    protected DbSet<T> Entities { get; } = db.Set<T>();
    
    public Task<T?> FindByIdAsync(Guid id, CancellationToken ct) => Entities.FirstOrDefaultAsync(e => e.Id == id, ct);

    public void Add(T entity) => Entities.Add(entity);
    
    // Children removed by db cascade
    public void Remove(T entity) => Entities.Remove(entity);
}