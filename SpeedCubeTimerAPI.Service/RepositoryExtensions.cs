using SpeedCubeTimerAPI.Domain.Entities;
using SpeedCubeTimerAPI.Domain.Exceptions;
using SpeedCubeTimerAPI.Domain.Interfaces;

namespace SpeedCubeTimerAPI.Service;

public static class RepositoryExtensions
{
    public static async Task<Cube> GetByIdOrThrowAsync(this ICubeRepository cubes, Guid id, CancellationToken ct) 
        => await cubes.FindByIdAsync(id, ct) ?? throw new CubeNotFoundException();
    
    public static async Task<Session> GetByIdOrThrowAsync(this ISessionRepository sessions, Guid id, CancellationToken ct)
        => await sessions.FindByIdAsync(id, ct) ?? throw new SessionNotFoundException();
    
    public static async Task<Session> GetOfCubeOrThrowAsync(this ISessionRepository sessions, Guid id, Guid cubeId, CancellationToken ct)
        => await sessions.FindByIdAsync(id, ct) is { } session && session.CubeId == cubeId ? session : throw new SessionNotFoundException();
    
    public static async Task<Time> GetByIdOrThrowAsync(this ITimeRepository times, Guid id, CancellationToken ct)
        => await times.FindByIdAsync(id, ct) ?? throw new TimeNotFoundException();
}