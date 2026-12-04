using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public sealed class EfCubeRepository(AppDbContext db) : ICubeRepository
{
    public Task<Cube?> FindByIdAsync(Guid id, CancellationToken ct) => db.Cubes.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Cube>> ListAsync(CancellationToken ct)
        => await db.Cubes
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);
    
    public Task<Cube> SaveAsync(Cube cube, CancellationToken ct) => db.SaveTrackedAsync(cube, ct);

    // The sessions and the times are removed in cascade by the database itself
    public async Task DeleteAsync(Cube cube, CancellationToken ct)
    {
        db.Cubes.Remove(cube);
        await db.SaveChangesAsync(ct);
    }
}