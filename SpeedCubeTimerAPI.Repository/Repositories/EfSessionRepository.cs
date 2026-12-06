using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public sealed class EfSessionRepository(AppDbContext db) : EfRepository<Session>(db), ISessionRepository
{
    public async Task<IReadOnlyList<Session>> ListByCubeAsync(Guid cubeId, CancellationToken ct)
        => await Entities
            .Where(x => x.CubeId == cubeId)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);
    
}