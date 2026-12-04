using Microsoft.EntityFrameworkCore;

namespace SpeedCubeTimerAPI.Repository.Persistence;

internal static class DbContextExtensions
{
    // A new entity is not tracked yet, so we add it, loaded ones are already tracked
    public static async Task<T> SaveTrackedAsync<T>(this AppDbContext db, T entity, CancellationToken ct)
        where T : class
    {
        if (db.Entry(entity).State == EntityState.Detached)
            db.Add(entity);

        await db.SaveChangesAsync(ct);
        return entity;
    }
}