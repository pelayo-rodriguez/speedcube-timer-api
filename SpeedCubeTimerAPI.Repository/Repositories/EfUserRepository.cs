using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;

namespace SpeedCubeTimerAPI.Repository.Repositories;

public sealed class EfUserRepository(AppDbContext db) : IUserRepository
{
    public async Task<User?> FindBySubjectAsync(string subject, CancellationToken ct)
        => await db.Users
            .Where(u => u.Subject == subject)
            .SingleOrDefaultAsync(ct);

    public void Add(User user) => db.Users.Add(user);
}