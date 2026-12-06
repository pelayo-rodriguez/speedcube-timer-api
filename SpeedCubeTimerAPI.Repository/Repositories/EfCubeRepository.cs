using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public sealed class EfCubeRepository(AppDbContext db) : EfRepository<Cube>(db), ICubeRepository
{
    public async Task<IReadOnlyList<Cube>> ListAsync(CancellationToken ct)
        => await Entities
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);
}