using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public sealed class EfTimeRepository(AppDbContext db) : EfRepository<Time>(db), ITimeRepository
{
    public async Task<IReadOnlyList<Time>> ListBySessionAsync(Guid sessionId, CancellationToken ct)
        => await Entities
            .Where(x => x.SessionId == sessionId)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

}