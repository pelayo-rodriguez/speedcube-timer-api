using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public sealed class EfTimeRepository(AppDbContext db) : ITimeRepository
{
    public Task<Time?> FindByIdAsync(Guid id, CancellationToken ct) => db.Times.FirstOrDefaultAsync(x => x.Id == id, ct);
    
    public async Task<IReadOnlyList<Time>> ListBySessionAsync(Guid sessionId, CancellationToken ct)
        => await db.Times
            .Where(x => x.SessionId == sessionId)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);

    public Task<Time> SaveAsync(Time time, CancellationToken ct) => db.SaveTrackedAsync(time, ct);

    public async Task DeleteAsync(Time time, CancellationToken ct)
    {
        db.Times.Remove(time);
        await db.SaveChangesAsync(ct);
    }
}