using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public sealed class EfSessionRepository(AppDbContext db) : ISessionRepository
{
    public Task<Session?> FindByIdAsync(Guid id, CancellationToken ct) 
        => db.Sessions.FirstOrDefaultAsync(x => x.Id == id, ct);
    
    public async Task<IReadOnlyList<Session>> ListByCubeAsync(Guid cubeId, CancellationToken ct)
        => await db.Sessions
            .Where(x => x.CubeId == cubeId)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToListAsync(ct);
    
    public Task<Session> SaveAsync(Session session, CancellationToken ct) => db.SaveTrackedAsync(session, ct);

    // The times will be cascade deleted by the database
    public async Task DeleteAsync(Session session, CancellationToken ct)
    {
        db.Sessions.Remove(session);
        await db.SaveChangesAsync(ct);
    }
}