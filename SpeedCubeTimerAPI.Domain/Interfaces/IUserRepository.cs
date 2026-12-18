using SpeedCubeTimerAPI.Domain.Entities;

namespace SpeedCubeTimerAPI.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> FindBySubjectAsync(string subject, CancellationToken ct);
    void Add(User user);
}